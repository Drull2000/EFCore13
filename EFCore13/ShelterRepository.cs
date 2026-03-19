// ShelterRepository.cs
using Dapper;
using EFCore13.Entities;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Linq;

public class ShelterRepository
{
    private string _connectionString = "Data Source=shelter.db";

    public ShelterRepository()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        // Создаём таблицы если их нет
        conn.Execute(@"CREATE TABLE IF NOT EXISTS Adopters (
                           Id INTEGER PRIMARY KEY AUTOINCREMENT,
                           Name TEXT NOT NULL,
                           Phone TEXT NOT NULL
                       )");
        conn.Execute(@"CREATE TABLE IF NOT EXISTS Dogs (
                           Id INTEGER PRIMARY KEY AUTOINCREMENT,
                           Name TEXT NOT NULL,
                           Age INTEGER NOT NULL,
                           Breed TEXT NOT NULL,
                           IsAdopted INTEGER NOT NULL DEFAULT 0,
                           AdopterId INTEGER,
                           FOREIGN KEY(AdopterId) REFERENCES Adopters(Id)
                       )");
    }

    public void AddDog(Dog dog)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("INSERT INTO Dogs (Name, Age, Breed) VALUES (@Name, @Age, @Breed)", dog);
    }

    public void AddAdopter(Adopter adopter)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("INSERT INTO Adopters (Name, Phone) VALUES (@Name, @Phone)", adopter);
    }

    public List<Dog> GetDogs(bool onlyAvailable = false)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (onlyAvailable)
            return conn.Query<Dog>("SELECT * FROM Dogs WHERE IsAdopted = 0").ToList();
        return conn.Query<Dog>("SELECT * FROM Dogs").ToList();
    }

    public List<Adopter> GetAdopters()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.Query<Adopter>("SELECT * FROM Adopters").ToList();
    }

    public void AdoptDog(int dogId, int adopterId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("UPDATE Dogs SET IsAdopted = 1, AdopterId = @AdopterId WHERE Id = @DogId",
            new { AdopterId = adopterId, DogId = dogId });
    }
}