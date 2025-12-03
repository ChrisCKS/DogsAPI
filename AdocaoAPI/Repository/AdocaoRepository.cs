using AdocaoAPI.Databse;
using Dapper;
using DogLibrary.Model;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace AdocaoAPI.Repository
{
    public class AdocaoRepository
    {
        private readonly DatabaseConnection _connection;

        public AdocaoRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public async Task<DoacaoResponseDTO> BuscaRacaId(string id) 
        {
            var sql = @"SELECT Id, Tipo, Name,
                            LifeMin, LifeMax,
                            MaleWeightMin, MaleWeightMax,
                            FemaleWeightMin, FemaleWeightMax
                            FROM Breeds
                            WHERE Id = @Id";

            using var connection = _connection.GetConnection();

            return await connection.QueryFirstOrDefaultAsync<DoacaoResponseDTO>(sql, new { Id = id });
        }

        public async Task InsertRaca(DoacaoResponseDTO dto)
        {
            var sql = @" INSERT INTO Breeds (Id, Tipo, Name, LifeMin, LifeMax, MaleWeightMin, MaleWeightMax, FemaleWeightMin, FemaleWeightMax)
                      VALUES (@Id, @Tipo, @Name, @LifeMin, @LifeMax, @MaleWeightMin, @MaleWeightMax, @FemaleWeightMin, @FemaleWeightMax)";

            using var conn = _connection.GetConnection();

            await conn.ExecuteAsync(sql, dto);
        }

        public async Task<IEnumerable<DoacaoResponseDTO>> ListarRacas()
        {
            var sql = @"SELECT 
                            Id, Tipo, Name,
                            LifeMin, LifeMax,
                            MaleWeightMin, MaleWeightMax,
                            FemaleWeightMin, FemaleWeightMax
                        FROM Breeds";

            using var conn = _connection.GetConnection();

            return await conn.QueryAsync<DoacaoResponseDTO>(sql);
        }
    }
}
