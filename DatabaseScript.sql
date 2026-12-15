create database ToDoDbEng; 
go 

create table Categories
(
Id int identity(1,1) primary key, 
Name varchar(100) not null 
)

go 

create table Tasks 
(
Id int identity(1,1) primary key, 
Title varchar(200) not null, 
Description varchar(1000) null, 
CategoryId int not null references Categories(Id), 
DueDate date null, 
IsCompleted bit not null default 0 
)

go 

insert into Categories(Name) 
values ('Work'), ('Personal'), ('Shopping') 

insert into Tasks (Title, Description, CategoryId, DueDate)
values ('Finish report', 'Q4 summary', 1, getdate()+3), 
('Buy milk', null, 3, getdate()+1)

