# EnterBridge Case Study 07/06/26
Author: Jahlil Milis

A Blazor web application designed to show products and pricing data, create new orders, and show pre-existing orders.

Application does not run locally due to time constraint, but will be expanded on over time

Resources Used:
	* Microsoft Copilot as an AI assistant to check for ideas
	* Microsoft documentation
	
Summary
	This will be a .NET MVC web application that will allow users to create orders. All orders will be stored in a MySQL database. Upon opening the application, users will be asked to enter in their name and their level. All users will be able to create orders by selecting the products and the prices with each product. The data is being retrieved from the building supplies company REST API.
## Features
	* Entity Framework Core: Seamless data persistence with MySQL.
	* MySQL: MySQL database used to store order data.
	
### TO DO
	* Create DTO classes to retrieve Product and Price data from the API
	* Create a page to use a user already in the database or to add a User.
	* Add a column in the Order table on Notes to explain why an order may have been rejected.
	* Create environment files so that the company can test and run this application in different environments (PROD, DEV, QA)
	* Add search feature for user to be able to find different items based on different filters and connect it to /api/products
	* Create a product response which would combine Products and Price data in one Json object 
