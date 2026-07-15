create  database MVC5DB
go
use MVC5DB
go
create table Product
(
Id tinyint identity primary key,
Name varchar(50) unique not null,
ImagePath nvarchar(max) null,
Price money not null check (Price>0)
)

create table InvoiceMaster
(
InvId int identity primary key,
Invdate smalldatetime not  null default getdate(),
CustomerName varchar(50) null,
Salesman varchar(50) null
)

create table InvoiceDetails
(
Sl bigint identity primary key,
InvId int not null  references  InvoiceMaster(InvId),

ItemId tinyint not null references  Product(Id),

Quantity int not null check (Quantity> 0),

UnitPrice money not null check (UnitPrice> 0),

Total as UnitPrice * Quantity

)



