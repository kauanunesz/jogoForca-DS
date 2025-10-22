Create database jogoForca;
use jogoForca;

-- jogador, Partida, Palavras

create table jogador(
id int primary key auto_increment,
nm_jogador varchar(50) not null,
qt_vitorias int,
qt_derrotas int
);

create table palavra(
id int primary key auto_increment,
palavra varchar(40) not null,
dica varchar (100) not null
);

INSERT INTO palavra (palavra, dica) VALUES
('Slenderman', 'Homem alto, magro e sem rosto.'),
('Bloody Mary', 'Aparece no espelho se disser seu nome três vezes.'),
('Bigfoot', 'Criatura peluda que vive nas florestas da América do Norte.'),
('Mothman', 'Ser alado associado a desastres iminentes.'),
('Hookman', 'Assassino com um gancho no lugar da mão.'),
('Jersey Devil', 'Monstro alado que assombra os pântanos de Nova Jérsei.'),
('Rake', 'Criatura pálida, com olhos brilhantes, que observa dorminhocos.'),
('Black Shuck', 'Cão fantasma gigante que aparece em estradas inglesas.'),
('Bell Witch', 'Espírito vingativo qatormentou uma família no Tennessee.'),
('Lizard Man', 'Ser meio homem, meio réptil visto em pântanos da Carolina do Sul.'),
('Chupacabra', 'Criatura que suga o sangue de cabras e outros animais.'),
('Wendigo', 'Espírito canibal do frio e da fome, vindo de lendas indígenas.'),
('Boogeyman', 'A criatura que as crianças temem debaixo da cama.'),
('Grey Aliens', 'Seres extraterrestres baixos, de pele cinza e olhos grandes.');

select * from jogador;
select * from palavra;	
truncate jogador;	

set @nome = 'Kauã';
UPDATE jogador SET qt_vitorias = qt_vitorias + 1 WHERE nm_jogador = @nome;
UPDATE jogador SET qt_derrotas = qt_derrotas + 1 WHERE LOWER(TRIM(nm_jogador)) = LOWER(TRIM(@nome));

set @qtJogador = (select count(*) from jogador where nm_jogador = @nome);
select palavra, dica from palavra order by rand() limit 1;

SELECT 
  ROW_NUMBER() OVER(ORDER BY qt_vitorias DESC) AS Posição,
  nm_jogador as Jogador,
  qt_vitorias as Vitórias,
  qt_derrotas as Derrotas
FROM jogador
Order By Posição Desc;