using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Linq;

public static class BD
{
    private static string _connectionString = @"Server=localhost; DataBase=QuizMaster_TC; Integrated Security=True; TrustServerCertificate=True;";

    public static SqlConnection ObtenerConexion()
    {
        return new SqlConnection(_connectionString);
    }

    public static List<Categoria> ObtenerCategorias()
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var query = @"SELECT IdTema AS IDCategoria, Titulo AS Nombre FROM Temas";
            var categorias = connection.Query<Categoria>(query).ToList();
            return categorias;
        }
    }

    public static List<Dificultad> ObtenerDificultades()
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var query = "SELECT IdNivel AS IDDificultad, Titulo AS Nombre FROM Niveles";
            var dificultades = connection.Query<Dificultad>(query).ToList();
            return dificultades;
        }
    }

    public static List<Pregunta> ObtenerPreguntas(int dificultad, int categoria)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            string baseQuery = @"SELECT IdCuestion AS IDPregunta, Texto AS Enunciado, IdTema AS IDCategoria, IdNivel AS IDDificultad, Imagen AS Foto
                                 FROM Cuestiones";

            if (dificultad == -1 && categoria == -1)
            {
                var preguntas = connection.Query<Pregunta>(baseQuery).ToList();
                return preguntas;
            }
            else if (dificultad == -1)
            {
                var query = baseQuery + " WHERE IdTema = @categoria";
                var preguntas = connection.Query<Pregunta>(query, new { categoria }).ToList();
                return preguntas;
            }
            else if (categoria == -1)
            {
                var query = baseQuery + " WHERE IdNivel = @dificultad";
                var preguntas = connection.Query<Pregunta>(query, new { dificultad }).ToList();
                return preguntas;
            }
            else
            {
                var query = baseQuery + " WHERE IdNivel = @dificultad AND IdTema = @categoria";
                var preguntas = connection.Query<Pregunta>(query, new { dificultad, categoria }).ToList();
                return preguntas;
            }
        }
    }

    public static List<Respuesta> ObtenerRespuestas(int pregunta)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var query = @"SELECT IdAlternativa AS ID, IdCuestion AS IdPregunta, Orden AS Opcion, Descripcion AS Texto, EsCorrecta AS Correcta, Imagen AS Foto
                          FROM Alternativas
                          WHERE IdCuestion = @pregunta
                          ORDER BY Orden";
            var respuestas = connection.Query<Respuesta>(query, new { pregunta }).ToList();
            return respuestas;
        }
    }

    public static void GuardarPuntaje(DateTime fechaHora, string username, int puntaje)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var insertSql = @"INSERT INTO Puntuaciones (Momento, Jugador, Puntos) VALUES (@fechaHora, @username, @puntaje)";
            connection.Execute(insertSql, new { fechaHora, username, puntaje });
        }
    }

    public static List<HighScore> ObtenerHighScores()
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var selectSql = @"SELECT TOP 20 IdPuntuacion AS ID, Momento AS FechaHora, Jugador AS Username, Puntos AS Puntaje FROM Puntuaciones ORDER BY Puntos DESC, Momento ASC";
            var lista = connection.Query<HighScore>(selectSql).ToList();
            return lista;
        }
    }

    public static int ObtenerRankingPorPuntaje(int puntaje)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            var sql = @"SELECT COUNT(*) FROM Puntuaciones WHERE Puntos > @puntaje";
            int mayores = connection.ExecuteScalar<int>(sql, new { puntaje });
            return mayores + 1;
        }
    }
}
