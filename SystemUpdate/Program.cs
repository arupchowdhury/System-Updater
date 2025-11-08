using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;

namespace SystemUpdate
{
    class Program
    {
       
        public static string SourceCon = string.Empty;
        public static string DestinyCon = string.Empty;

        static string file = @"\logs" + DateTime.Now.ToString("yyyyMMdd_hhmmss")+".txt";
        static string directory = Directory.GetCurrentDirectory() + file;
        //static StreamWriter sw;


        static void Main(string[] args)
        {
            var msSql = new MsSqlDB();
            var access = new AccessDB();
            
            var sw=File.CreateText(directory);          
        

            Console.WriteLine("===========Source Database Information==========");
            access.ProviderName = @"Microsoft.ACE.OLEDB.12.0";
            Console.Write("System File Path: ");
            access.Path=Console.ReadLine();
            Console.Write("System DB: ");
            access.DbName = Console.ReadLine();

            Console.WriteLine("\n===========Destination Database Information==========");
            Console.Write("SQL Datasource: ");
            msSql.Datasource = Console.ReadLine();
            Console.Write("SQL Server User Id: ");
            msSql.UserId = Console.ReadLine();
            Console.Write("SQL Server User Password: ");
            msSql.PassWord = Console.ReadLine();
            Console.Write("SQL Server Database Name: ");
            msSql.DataBase = Console.ReadLine();

            


            try
            {
                var acceCon = SourceConString(access);
                var sqlCon = DestinationConString(msSql);



                var list = SourceList(acceCon);
                foreach (var item in list)
                {
                    try
                    {
                        var msg = ExecuteQuery(item, sqlCon);
                        if (msg == 0)
                        {
                            sw.WriteLine($"{item.ScriptName}: Executed successfully");
                            Console.WriteLine($"{item.ScriptName}: Executed successfully");
                        }

                    }
                    catch (Exception ex)
                    {
                        sw.WriteLine(ex.Message);
                        
                    }
                    
                    UpdateSource(item, acceCon);
                }
            }
            catch (Exception ex)
            {
                sw.WriteLine(ex.Message);                
            }
            sw.FlushAsync();
            Console.WriteLine("=====================Process has been completed============");
            Console.ReadKey();
        }

        public static List<Source> SourceList(string constring)
        {
            //constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\BGW PROJECT\SystemUpdater\SystemUpdate\System.accdb;Persist Security Info=True";
            OleDbConnection con = new OleDbConnection(constring);
            
            try
            {
                string sqlcom = $"SELECT * FROM Source";
                
                OleDbCommand cmd = new OleDbCommand(sqlcom, con);
                con.Open();
                OleDbDataReader reader = cmd.ExecuteReader();
                var list = new List<Source>();
                if (reader.HasRows)
                    while (reader.Read())
                    {
                        list.Add(
                             new Source
                             {
                                 Id = reader.GetInt32(0),
                                 ScriptName = reader.GetString(1),
                                 ScriptDetails = reader.GetString(2),
                                 CreateDate = reader.GetDateTime(3),
                                 IsExecuted = reader.GetBoolean(4)
                             }
                            );
                    }
                reader.Close();
                con.Close();
                return list;
            }
            catch (Exception ex)
            {
                con.Close();
                Console.WriteLine(ex.Message);
                throw ex;
            }
        }

        public static int ExecuteQuery(Source smodel,string scon)
        {
            
            SqlConnection con = new SqlConnection(scon);
            try
            {
                string sqlcmd = smodel.ScriptDetails;
                string sqlcmdinsert = $"INSERT INTO SQLLogs SELECT {smodel.Id},'{smodel.ScriptName}','{smodel.ScriptDetails}','{smodel.CreateDate}','{DateTime.Now}'";
                if (smodel.IsExecuted == true)
                {
                    throw new Exception($"{smodel.ScriptName}: This had been executed before.");
                }
                SqlCommand cmd = new SqlCommand(sqlcmd, con);
                SqlCommand cmd1 = new SqlCommand(sqlcmdinsert, con);
                con.Open();
                
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                con.Close();
              
                return 0;
            }
            catch (Exception ex)
            {
                con.Close();                
                throw ex;
            }
        }

        public static void UpdateSource(Source smodel, string scon)
        {

            OleDbConnection con = new OleDbConnection(scon);
            try
            {
                
                string sqlcmdinsert = $"UPDATE Source SET IsExecuted={true} WHERE Id={smodel.Id}";
                if (smodel.IsExecuted == true)
                {
                    return;
                }
                
                OleDbCommand cmd = new OleDbCommand(sqlcmdinsert, con);
                con.Open();
                cmd.ExecuteNonQuery();                
                con.Close();               
            }
            catch (Exception ex)
            {
                con.Close();
                Console.WriteLine(ex.Message);                
                throw ex;
            }
        }

        public static string SourceConString(AccessDB model)
        {
            try
            {
                var conStr = $"Provider={model.ProviderName};Data Source={model.Path}"+@"\"+$"{model.DbName}.accdb;Persist Security Info=True";
                return conStr;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string DestinationConString(MsSqlDB model)
        {
            try
            {               
                var conStr = $"Data Source={model.Datasource};Initial Catalog ={model.DataBase};User ID={model.UserId};Password={model.PassWord};persist security info = True";
                return conStr;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
