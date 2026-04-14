create database task

use task

go 
create schema l
go

create table l.actor
(
 act_id int primary key,
 act_fname varchar(20) ,
 act_lname varchar(20),
 act_gender char(1)
)

create table l.directors
(
dir_id int primary key,
dir_fname varchar(20),
dir_lname varchar(20)
)
create table l.movie
(
mov_id int primary key,
mov_title char(50),
mov_year int,
mov_time int,
mov_lang char(50),
mov_dt_rel date,
mov_rel_country char(5)
)

create table l.genres
(
gen_id int primary key,
gen_title varchar(20)
)

create table l.reviewer
(
rev_id int primary key,
rev_name char(30)
)
create table l.move_diraction
(
dir_id int,
mov_id int,
primary key (dir_id , mov_id),
FOREIGN KEY (dir_id) references  l.directors(dir_id),
FOREIGN KEY (mov_id) references  l.movie(mov_id)
)

create table l.move_cast
(
act_id int,
mov_id int,
primary key (act_id,mov_id),
FOREIGN KEY (act_id)  references  l.actor(act_id),
FOREIGN KEY (mov_id)  references  l.movie(mov_id),
rol char(30)

)
 create table l.movie_genres
 (
 mov_id int,
 gen_id int,
 primary key (mov_id,gen_id),

  FOREIGN KEY (mov_id)  references  l.movie(mov_id),
  FOREIGN KEY (gen_id)  references  l.genres(gen_id)
 )

 create table l.rating
 (
 mov_id int,
 rev_id int,
 rev_stars int,
 num_o_ratings int,
 primary key (rev_id , mov_id),

 FOREIGN KEY (mov_id) references  l.movie(mov_id),
 FOREIGN KEY (rev_id) references l.reviewer(rev_id)
 )

