using System.Data.SqlClient;
using Weiqi.Data.Models;

namespace Weiqi.Data;

public class GameRecordRepository
{
    public List<GameRecord> GetAll()
    {
        var records = new List<GameRecord>();
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, Name, BlackPlayer, WhitePlayer, BoardSize, CreatedAt, UpdatedAt, Notes 
              FROM GameRecords ORDER BY CreatedAt DESC", conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new GameRecord
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                BlackPlayer = reader.IsDBNull(2) ? null : reader.GetString(2),
                WhitePlayer = reader.IsDBNull(3) ? null : reader.GetString(3),
                BoardSize = reader.GetInt32(4),
                CreatedAt = reader.GetDateTime(5),
                UpdatedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                Notes = reader.IsDBNull(7) ? null : reader.GetString(7)
            });
        }
        return records;
    }

    public GameRecord? GetById(int id)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, Name, BlackPlayer, WhitePlayer, BoardSize, CreatedAt, UpdatedAt, Notes 
              FROM GameRecords WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        var record = new GameRecord
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            BlackPlayer = reader.IsDBNull(2) ? null : reader.GetString(2),
            WhitePlayer = reader.IsDBNull(3) ? null : reader.GetString(3),
            BoardSize = reader.GetInt32(4),
            CreatedAt = reader.GetDateTime(5),
            UpdatedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            Notes = reader.IsDBNull(7) ? null : reader.GetString(7)
        };
        reader.Close();

        record.Moves = GetMovesByGameId(id, conn);
        return record;
    }

    public int Insert(GameRecord record)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var cmd = new SqlCommand(
                @"INSERT INTO GameRecords (Name, BlackPlayer, WhitePlayer, BoardSize, CreatedAt, Notes)
                  VALUES (@Name, @BlackPlayer, @WhitePlayer, @BoardSize, @CreatedAt, @Notes);
                  SELECT SCOPE_IDENTITY();", conn, transaction);

            cmd.Parameters.AddWithValue("@Name", record.Name);
            cmd.Parameters.AddWithValue("@BlackPlayer", (object?)record.BlackPlayer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@WhitePlayer", (object?)record.WhitePlayer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BoardSize", record.BoardSize);
            cmd.Parameters.AddWithValue("@CreatedAt", record.CreatedAt);
            cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

            var id = Convert.ToInt32(cmd.ExecuteScalar());
            record.Id = id;

            foreach (var move in record.Moves)
            {
                InsertMove(move, id, conn, transaction);
            }

            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(GameRecord record)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var cmd = new SqlCommand(
                @"UPDATE GameRecords 
                  SET Name = @Name, BlackPlayer = @BlackPlayer, WhitePlayer = @WhitePlayer, 
                      BoardSize = @BoardSize, UpdatedAt = @UpdatedAt, Notes = @Notes
                  WHERE Id = @Id", conn, transaction);

            cmd.Parameters.AddWithValue("@Id", record.Id);
            cmd.Parameters.AddWithValue("@Name", record.Name);
            cmd.Parameters.AddWithValue("@BlackPlayer", (object?)record.BlackPlayer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@WhitePlayer", (object?)record.WhitePlayer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BoardSize", record.BoardSize);
            cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
            cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);

            cmd.ExecuteNonQuery();

            var deleteCmd = new SqlCommand("DELETE FROM MoveRecords WHERE GameRecordId = @GameRecordId", conn, transaction);
            deleteCmd.Parameters.AddWithValue("@GameRecordId", record.Id);
            deleteCmd.ExecuteNonQuery();

            foreach (var move in record.Moves)
            {
                InsertMove(move, record.Id, conn, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Delete(int id)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();
        var cmd = new SqlCommand("DELETE FROM GameRecords WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private List<MoveRecord> GetMovesByGameId(int gameId, SqlConnection conn)
    {
        var moves = new List<MoveRecord>();
        var cmd = new SqlCommand(
            @"SELECT Id, GameRecordId, MoveNumber, Color, X, Y, IsPass, CapturedStones
              FROM MoveRecords WHERE GameRecordId = @GameRecordId ORDER BY MoveNumber", conn);
        cmd.Parameters.AddWithValue("@GameRecordId", gameId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            moves.Add(new MoveRecord
            {
                Id = reader.GetInt32(0),
                GameRecordId = reader.GetInt32(1),
                MoveNumber = reader.GetInt32(2),
                Color = reader.GetInt32(3),
                X = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                Y = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                IsPass = reader.GetBoolean(6),
                CapturedStones = reader.IsDBNull(7) ? null : reader.GetString(7)
            });
        }
        return moves;
    }

    private void InsertMove(MoveRecord move, int gameId, SqlConnection conn, SqlTransaction transaction)
    {
        var cmd = new SqlCommand(
            @"INSERT INTO MoveRecords (GameRecordId, MoveNumber, Color, X, Y, IsPass, CapturedStones)
              VALUES (@GameRecordId, @MoveNumber, @Color, @X, @Y, @IsPass, @CapturedStones)", conn, transaction);

        cmd.Parameters.AddWithValue("@GameRecordId", gameId);
        cmd.Parameters.AddWithValue("@MoveNumber", move.MoveNumber);
        cmd.Parameters.AddWithValue("@Color", move.Color);
        cmd.Parameters.AddWithValue("@X", (object?)move.X ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Y", (object?)move.Y ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IsPass", move.IsPass);
        cmd.Parameters.AddWithValue("@CapturedStones", (object?)move.CapturedStones ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }
}
