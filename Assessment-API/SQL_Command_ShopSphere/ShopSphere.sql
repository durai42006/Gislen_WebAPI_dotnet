create database ShopSphere;

use ShopSphere;


create table Roles(
	RoleId int primary key identity,
	RoleName varchar(50)
);


insert into Roles(RoleName)
values ('Admin'), ('User');



create table Users(
	UserId int primary key identity,
	Name varchar(100),
	Email varchar(255) unique,
	Password nvarchar(255),
	RoleId int references Roles(RoleId),
	CreatedAt DateTime
);

drop table Users;

create table Products
(
	ProductId int primary key identity,
	ProductName nvarchar(255),
	Description nvarchar(500),
	ProductPrice decimal(10,2),
	Stock int
);


insert into Products(ProductName, Description, ProductPrice, Stock) values
('Apple', 'It is fruit Category. Healthy for life', 120.50, 20);

create table Carts
(
	CartId int primary key identity,
	UserId int references Users(UserId),
	ProductId int references Products(ProductId),
	Quantity int
);


drop table Carts;

select * from Roles;
select * from Users;
select * from Products;
select * from Carts;

