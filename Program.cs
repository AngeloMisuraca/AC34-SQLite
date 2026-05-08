using System.Data.SQLite;

internal class Program
{
    private static void Main(string[] args)
    {
        bool bucle = true;

        string connectionString = "Data Source=personas.db";
        SQLiteConnection connection = new SQLiteConnection(connectionString);

        connection.Open();

        string createTableQuerry = "CREATE TABLE IF NOT EXISTS Personas (Id INTEGER PRIMARY KEY AUTOINCREMENT, Nombre TEXT, Edad INT)";
        SQLiteCommand createTableCommand = new SQLiteCommand(createTableQuerry, connection);
        createTableCommand.ExecuteNonQuery();

        while (bucle == true)
        {
            System.Console.WriteLine("---Menu de Opciones---");
            System.Console.WriteLine("1. Crear Registro");
            System.Console.WriteLine("2. Listar registro");
            System.Console.WriteLine("3. Buscar registro por nombre");
            System.Console.WriteLine("4. actualizar Registro");
            System.Console.WriteLine("5. Borrar Registro");
            System.Console.WriteLine("0. Salir");
            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    CrearRegistro(connection);
                    break;
                case 2:
                    Listar(connection);
                    break;
                case 3:
                    BuscarPorNombre(connection);
                    break;
                case 4:
                    Actualizar(connection);
                    break;
                case 5:
                    Eliminar(connection);
                    break;
                case 0:
                    System.Console.WriteLine("Saliendo...");
                    bucle = false;
                    break;
                default:
                    System.Console.WriteLine("Opción no valida x_x ");
                    break;
            }
        }
        connection.Close();
    }

    public static void CrearRegistro(SQLiteConnection connection)
    {
        System.Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        string insertQuery = "INSERT INTO Personas (Nombre, Edad) VALUES (@Nombre, @Edad)";
        SQLiteCommand insertCommand = new SQLiteCommand(insertQuery, connection);
        insertCommand.Parameters.AddWithValue("@Nombre", nombre);
        insertCommand.Parameters.AddWithValue("@Edad", edad);
        insertCommand.ExecuteNonQuery();
        System.Console.WriteLine("Usuario registrado");
    }

    public static void Listar(SQLiteConnection connection)
    {
        string insertQuery = "Select * FROM Personas";
        SQLiteCommand selectCommand = new SQLiteCommand(insertQuery, connection);
        SQLiteDataReader result = selectCommand.ExecuteReader();

        while (result.Read())
        {
            System.Console.WriteLine("Id = {0}, Nombre = {1}, Edad = {2}", result["Id"], result["Nombre"], result["Edad"]);
        }
    }

    public static void BuscarPorNombre(SQLiteConnection connection)
    {
        System.Console.Write("Nombre de usuario a buscar: ");
        string nombre = Console.ReadLine();

        string insertQuery = "Select Nombre, Edad FROM Personas WHERE Nombre = @nombre";
        SQLiteCommand selectCommand = new SQLiteCommand(insertQuery, connection);
        selectCommand.Parameters.AddWithValue("@nombre", nombre);
        SQLiteDataReader result = selectCommand.ExecuteReader();
        while (result.Read())
        {
            System.Console.WriteLine("Nombre = {0}, Edad = {1}", result["Nombre"], result["Edad"]);
        }
    }

    public static void Actualizar(SQLiteConnection connection)
    {
        System.Console.Write("Nuevo Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Nueva Edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        Console.Write("id?");
        int Id = Convert.ToInt32(Console.ReadLine());

        string updateQuery = "UPDATE Personas SET Edad = @edad, Nombre = @nombre WHERE Id = @Id";
        SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection);
        updateCommand.Parameters.AddWithValue("@nombre", nombre);
        updateCommand.Parameters.AddWithValue("@edad", edad);
        updateCommand.Parameters.AddWithValue("@Id", Id);
        updateCommand.ExecuteNonQuery();
        System.Console.WriteLine("Usuario actualizado...");
    }

    public static void Eliminar(SQLiteConnection connection)
    {
        System.Console.Write("Nombre de usuario a eliminar: ");
        string nombre = Console.ReadLine();

        string updateQuery = "DELETE FROM Personas Where Nombre = @nombre";
        SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection);
        updateCommand.Parameters.AddWithValue("@nombre", nombre);
        updateCommand.ExecuteNonQuery();
        System.Console.WriteLine("Nombre eliminado...");
    }
}
