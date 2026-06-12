
using System;
using System.IO;

class Basic
{
		static void Main()
		{
				string css = @"/* Simple CSS */
body {
	font-family: Arial, sans-serif;
	background-color: #f5f5f5;
	color: #333;
	margin: 0;
	padding: 20px;
}

.container {
	max-width: 800px;
	margin: 0 auto;
	background: #fff;
	padding: 20px;
	box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

h1 {
	color: #2c3e50;
}

a {
	color: #1e90ff;
	text-decoration: none;
}

/* End */";

				try
				{
						File.WriteAllText("style.css", css);
						Console.WriteLine("style.css created in the current directory.");
				}
				catch (Exception ex)
				{
						Console.WriteLine("Error writing file: " + ex.Message);
				}
		}
}
