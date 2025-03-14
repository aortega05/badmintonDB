using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data;
using System.Data;
using MySql.Data.MySqlClient;

namespace badmintonDB.Persistence
{
    class DBBroker
    {
        private static string _connectionString;
        private static MySqlConnection _connection;
        public static DBBroker _instance;

        private DBBroker()
        {
            DBBroker._connectionString = "server=localhost;database=badminton;uid=root;pwd=Escarabajo1.;charset=utf8;";
            DBBroker._connection = new MySqlConnection(DBBroker._connectionString);
        }
        public static DBBroker GetInstance()
        {
            if (DBBroker._instance == null)
            {
                DBBroker._instance = new DBBroker();
            }
            return DBBroker._instance;
        }
        public List<string[]> Read(string sql)
        //SELECT
        {
            List<string[]> result = new List<string[]>();
            MySqlCommand com = new MySqlCommand(sql, DBBroker._connection);
            this.connect();
            MySqlDataReader reader = com.ExecuteReader();
            while (reader.Read()) // para que vaya leyendo las consultas  de la lista de arrays
            {
                string[] row = new string[reader.FieldCount]; // tendrá las columnas que haya leido el Reader
                for (int i =0;i< reader.FieldCount;i++)
                {
                    row[i] = reader[i].ToString();

                }
                result.Add(row);
                    
            }
            reader.Close(); //desconectar de la BD
            this.disconnect();
            return result;


        }
        public int Change(string sql)
        //INSERT, UPDATE & DELETE
        {
            MySqlCommand com = new MySqlCommand(sql,DBBroker._connection);
            int result;
            this.connect();
            result = com.ExecuteNonQuery();
            this.disconnect();
            return result;
        }
        public void connect()
        {
            if(DBBroker._connection != null && DBBroker._connection.State == ConnectionState.Closed)
            {
                DBBroker._connection.Open(); //si tengo una instancia y esta cerrada se abrirá
            }
        }
        public void disconnect()
        {
            if (DBBroker._connection != null && DBBroker._connection.State == ConnectionState.Open)
            {
                DBBroker._connection.Close(); 
            }
        }
    }
}
