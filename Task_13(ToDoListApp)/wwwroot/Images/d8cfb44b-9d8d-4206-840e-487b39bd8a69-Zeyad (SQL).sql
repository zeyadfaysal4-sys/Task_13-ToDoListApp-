create database test_data

USE  test_data

go
create schema tet_schema
go

create table tet_schema.coutmes
(
id int, 
)

create database d_b

USE d_b

go 
create schema d_schema
go
drop schema d_schema;

create table t
(
id int,
f_name varchar(20),
l_name varchar(20),
phone varchar(12),
email varchar(16),
street varchar(20),
city varchar(20),
[state] int,
zip_code int,

)

exec sp_rename 't','ttable'
exec sp_rename 'ttable','emp'
alter table t
add traffic bigint
