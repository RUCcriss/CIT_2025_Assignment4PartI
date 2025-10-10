
using Npgsql;

var connectionString = "host=localhost;db=northwind;uid=bulskov;pwd=henrik";

var connection = new NpgsqlConnection(connectionString);

connection.Open();


var cmd = new NpgsqlCommand();

cmd.Connection = connection;
cmd.CommandText = "select * from categories";

var reader = cmd.ExecuteReader();

while(reader.Read())
{
    Console.WriteLine($"{reader.GetInt32(0)} {reader.GetString(1)}");
}
