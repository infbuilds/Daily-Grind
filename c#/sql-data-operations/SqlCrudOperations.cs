/*
 * TR: C# ADO.NET SQL CRUD İşlemleri (Kategori/Ürün Ekleme, Listeleme, Silme, Güncelleme)
 * NOT: 'Data Source' kısmına kendi yerel SQL Server adresinizi yazmalısınız.
 * 
 * EN: C# ADO.NET SQL CRUD Operations (Category/Product Add, List, Delete, Update)
 * NOTE: Set 'Data Source' to your own local SQL Server connection string.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
namespace Databasecrud
{
    class Program
    {
        static void Main(string[] args)
        {
            #region category add operation
            //Crud --> Create-Read-Update-Delete
            //Console.WriteLine("**** Menu Order Operation Panel ****");
            //Console.WriteLine();
            //Console.WriteLine("--------------------------------");

            //Console.Write("Category name you want to add: ");
            //string katagoryName = Console.ReadLine();
            //try
            //{
            //    SqlConnection BAGLANTİ = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=abdDb;Integrated Security=True");

            //    BAGLANTİ.Open();
            //    // CORRECTION: 'INSERT' written instead of 'İnsert'.
            //    SqlCommand KOMUT = new SqlCommand("INSERT INTO Table_catagoryy(CatagoryName) values(@p1)", BAGLANTİ);
            //    KOMUT.Parameters.AddWithValue("@p1", katagoryName);
            //    KOMUT.ExecuteNonQuery();
            //    BAGLANTİ.Close();
            //    Console.WriteLine("category successfully added");
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("error occurred" + e.Message);
            //}
            #endregion

            #region product add operation
            //String ürünismi;
            //decimal ürünfiyat;
            //Console.Write("Product Name: ");
            //ürünismi = Console.ReadLine();

            //Console.Write("Product Price: ");
            //ürünfiyat = decimal.Parse(Console.ReadLine());
            //try
            //{
            //    SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=abdDb;Integrated Security=True");
            //    baglanti.Open();
            //    SqlCommand komut = new SqlCommand("insert into tblproduc (ProducName, ProducePrıce, produceStatus) values (@p1, @p2, @p3)", baglanti);
            //    komut.Parameters.AddWithValue("@p1", ürünismi);
            //    komut.Parameters.AddWithValue("@p2", ürünfiyat);
            //    komut.Parameters.AddWithValue("@p3", true);
            //    komut.ExecuteNonQuery();
            //    baglanti.Close();
            //    Console.WriteLine("Product successfully Added");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error Occurred: " + ex.Message);
            //}
            //Console.Read();
            #endregion

            #region Product Listing Operation

            //SqlConnection connection = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=abdDb;Integrated Security=True");
            //connection.Open();
            //SqlCommand command = new SqlCommand("Select * from TblProduc", connection);
            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataTable dataTable = new DataTable();
            //adapter.Fill(dataTable);
            //foreach (DataRow row in dataTable.Rows)
            //{

            //    foreach (var iten in row.ItemArray)
            //    {
            //        Console.Write(iten.ToString() + "\t");
            //    }
            //    Console.WriteLine();


            //}
            //connection.Close();

            #endregion
            #region Delete Operation 
            //try
            //{
            //    Console.Write("Product ID to be Deleted: ");
            //    int producID = int.Parse(Console.ReadLine());
            //    SqlConnection connection = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=abdDb;Integrated Security=True");
            //    connection.Open();
            //    SqlCommand command = new SqlCommand("Delete  from TblProduc Where ProducId = @producID", connection);
            //    command.Parameters.AddWithValue("ProducId", producID);
            //    command.ExecuteNonQuery();
            //    connection.Close();
            //    Console.WriteLine("Successfully Deleted");
            //}
            //catch(Exception x)
            //{
            //    Console.WriteLine("Error Occurred: ", x);
            //}



            #endregion


            #region product Update Operation
            Console.Write("Product ID to Update: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Product Name to Update: ");
            String b = Console.ReadLine();

            Console.Write("Product Price to Update: ");
            decimal c = decimal.Parse(Console.ReadLine());

            SqlConnection connection = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=abdDb;Integrated Security=True");
            connection.Open();

            // We clarified parameter names:
            SqlCommand command = new SqlCommand("Update TblProduc set ProducName = @P1, ProducePrıce = @p2" +
                " where ProducId = @P3", connection);

           
           

            command.Parameters.AddWithValue("@p1 ", a);
            command.Parameters.AddWithValue("@p2", b); // This became @producprice
            command.Parameters.AddWithValue("@P3", c);
            command.ExecuteNonQuery();
            connection.Close();

            Console.WriteLine("Update successful!");
            Console.Read();
            #endregion





















            Console.Read();

        }
    }
}
