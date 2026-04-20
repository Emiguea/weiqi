using System.Data.SqlClient;
using Weiqi.Data.Models;

namespace Weiqi.Data;

public class PatternRepository
{
    public List<Pattern> GetAll()
    {
        var patterns = new List<Pattern>();
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, Name, Description, Category, BoardSize, CreatedAt 
              FROM Patterns ORDER BY Category, Name", conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            patterns.Add(new Pattern
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Category = reader.GetString(3),
                BoardSize = reader.GetInt32(4),
                CreatedAt = reader.GetDateTime(5)
            });
        }
        return patterns;
    }

    public List<Pattern> GetByCategory(string category)
    {
        var patterns = new List<Pattern>();
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, Name, Description, Category, BoardSize, CreatedAt 
              FROM Patterns WHERE Category = @Category ORDER BY Name", conn);
        cmd.Parameters.AddWithValue("@Category", category);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            patterns.Add(new Pattern
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Category = reader.GetString(3),
                BoardSize = reader.GetInt32(4),
                CreatedAt = reader.GetDateTime(5)
            });
        }
        return patterns;
    }

    public Pattern? GetById(int id)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand(
            @"SELECT Id, Name, Description, Category, BoardSize, CreatedAt 
              FROM Patterns WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        var pattern = new Pattern
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            Category = reader.GetString(3),
            BoardSize = reader.GetInt32(4),
            CreatedAt = reader.GetDateTime(5)
        };
        reader.Close();

        pattern.Moves = GetMovesByPatternId(id, conn);
        return pattern;
    }

    public int Insert(Pattern pattern)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var cmd = new SqlCommand(
                @"INSERT INTO Patterns (Name, Description, Category, BoardSize, CreatedAt)
                  VALUES (@Name, @Description, @Category, @BoardSize, @CreatedAt);
                  SELECT SCOPE_IDENTITY();", conn, transaction);

            cmd.Parameters.AddWithValue("@Name", pattern.Name);
            cmd.Parameters.AddWithValue("@Description", (object?)pattern.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Category", pattern.Category);
            cmd.Parameters.AddWithValue("@BoardSize", pattern.BoardSize);
            cmd.Parameters.AddWithValue("@CreatedAt", pattern.CreatedAt);

            var id = Convert.ToInt32(cmd.ExecuteScalar());
            pattern.Id = id;

            foreach (var move in pattern.Moves)
            {
                InsertPatternMove(move, id, conn, transaction);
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

    public void Update(Pattern pattern)
    {
        using var conn = DbConnection.CreateConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();

        try
        {
            var cmd = new SqlCommand(
                @"UPDATE Patterns 
                  SET Name = @Name, Description = @Description, Category = @Category, BoardSize = @BoardSize
                  WHERE Id = @Id", conn, transaction);

            cmd.Parameters.AddWithValue("@Id", pattern.Id);
            cmd.Parameters.AddWithValue("@Name", pattern.Name);
            cmd.Parameters.AddWithValue("@Description", (object?)pattern.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Category", pattern.Category);
            cmd.Parameters.AddWithValue("@BoardSize", pattern.BoardSize);

            cmd.ExecuteNonQuery();

            var deleteCmd = new SqlCommand("DELETE FROM PatternMoves WHERE PatternId = @PatternId", conn, transaction);
            deleteCmd.Parameters.AddWithValue("@PatternId", pattern.Id);
            deleteCmd.ExecuteNonQuery();

            foreach (var move in pattern.Moves)
            {
                InsertPatternMove(move, pattern.Id, conn, transaction);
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
        var cmd = new SqlCommand("DELETE FROM Patterns WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public List<string> GetAllCategories()
    {
        var categories = new List<string>();
        using var conn = DbConnection.CreateConnection();
        conn.Open();

        var cmd = new SqlCommand("SELECT DISTINCT Category FROM Patterns ORDER BY Category", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            categories.Add(reader.GetString(0));
        }
        return categories;
    }

    private List<PatternMove> GetMovesByPatternId(int patternId, SqlConnection conn)
    {
        var moves = new List<PatternMove>();
        var cmd = new SqlCommand(
            @"SELECT Id, PatternId, MoveNumber, Color, X, Y, Comment
              FROM PatternMoves WHERE PatternId = @PatternId ORDER BY MoveNumber", conn);
        cmd.Parameters.AddWithValue("@PatternId", patternId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            moves.Add(new PatternMove
            {
                Id = reader.GetInt32(0),
                PatternId = reader.GetInt32(1),
                MoveNumber = reader.GetInt32(2),
                Color = reader.GetInt32(3),
                X = reader.GetInt32(4),
                Y = reader.GetInt32(5),
                Comment = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }
        return moves;
    }

    private void InsertPatternMove(PatternMove move, int patternId, SqlConnection conn, SqlTransaction transaction)
    {
        var cmd = new SqlCommand(
            @"INSERT INTO PatternMoves (PatternId, MoveNumber, Color, X, Y, Comment)
              VALUES (@PatternId, @MoveNumber, @Color, @X, @Y, @Comment)", conn, transaction);

        cmd.Parameters.AddWithValue("@PatternId", patternId);
        cmd.Parameters.AddWithValue("@MoveNumber", move.MoveNumber);
        cmd.Parameters.AddWithValue("@Color", move.Color);
        cmd.Parameters.AddWithValue("@X", move.X);
        cmd.Parameters.AddWithValue("@Y", move.Y);
        cmd.Parameters.AddWithValue("@Comment", (object?)move.Comment ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }
}
