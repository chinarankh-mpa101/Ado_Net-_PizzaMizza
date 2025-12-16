using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Data;
using System.Data.SqlTypes;

namespace PizzaMizza
{
	internal class Program
	{
		static void Main(string[] args)
		{

			using SqlConnection connection = new SqlConnection("Server=(localdb)\\MSSQLLocalDB;Database= PizzaMizza;Trusted_connection=true;TrustServerCertificate=true");
			connection.Open();
		restart:
			Console.WriteLine("Welcome to Chinara's Pizza Mizza Restaurant");
			Console.WriteLine("1. Pizzalara baxin:");
			Console.WriteLine("2. Pizza elave edin:");
			Console.WriteLine("3. Pizza silin");
			string? input = Console.ReadLine();
			Console.Clear();
			switch (input)
			{
				case "1":
					PrintAllPizzas(connection);
					break;
				case "2":
				inputName:
					Console.Write("Elave etmek istediyiniz pizzanin adini daxil edin: ");
					string? name = Console.ReadLine();
					if (name == null || name.Length < 3)
					{
						Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin: ");
						goto inputName;
					}
				inputPrice:
					Console.Write("Elave etmek istediyiniz pizzanin qiymetini daxil edin: ");
					string? priceInput = Console.ReadLine();
					var isParsedPrice = decimal.TryParse(priceInput, out decimal price);
					if (!isParsedPrice)
					{
						Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin: ");
						goto inputPrice;
					}
				inputIngredient:
					Console.Write("Elave etmek istediyiniz pizzanin ingredient sayini daxil edin: ");
					string? ingredientCountInput = Console.ReadLine();
					var isParsedIngredientCount = int.TryParse(ingredientCountInput, out int ingredientCount);
					if (!isParsedIngredientCount)
					{
						Console.WriteLine("Zehmet olmasa ingredient sayini duzgun daxil edin meni yormayin");
						goto inputIngredient;
					}

					SqlCommand insertCommand = new($"insert into Pizzas values('{name}', {price}, {ingredientCount})", connection);
					var insertResult = insertCommand.ExecuteNonQuery();
					if (insertResult == 0)
					{
						Console.WriteLine("Pizzani elave etmek alinmadi ac qaldin");
					}
					else
					{
						Console.WriteLine("Pizza ugurla elave olundu, nus olsun");
					}
					break;
				case "3":
				deletedId:
					PrintAllPizzas(connection);

					Console.Write("Silmek istediyiniz pizzanin Id-sini daxil edin: ");
					string? idInput = Console.ReadLine();
					bool isParsedId = int.TryParse(idInput, out int id);
					if (!isParsedId)
					{
						Console.WriteLine("Zehmet olmasa duzgun id deyerini daxil edin: ");
						goto deletedId;
					}
					SqlCommand deleteCommand = new($"Delete from Pizzas where Id={id}",connection);
					var deletedPizzaResult=deleteCommand.ExecuteNonQuery();
					if (deletedPizzaResult == 0)
					{

					Console.WriteLine("Gonderdiyiniz Id-de pizza tapilmadi");
					}
					else
					{
						Console.WriteLine("Pizza ugurla silindi, ac qaldin yene");
					}
					break;
		
				default:
					Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin: ");
					break;

			}
			Console.WriteLine();
			goto restart;

		}

		private static void PrintAllPizzas(SqlConnection connection)
		{
			SqlCommand getAllCommand = new("Select * from Pizzas", connection);
			SqlDataAdapter adapter = new(getAllCommand);
			DataSet getAllDataSet = new();
			adapter.Fill(getAllDataSet);
			foreach (DataRow row in getAllDataSet.Tables[0].Rows)
			{
				Console.WriteLine(row["Id"] + " " + row["Name"] + " " + row["Price"]);
			}
		}
	}
}
