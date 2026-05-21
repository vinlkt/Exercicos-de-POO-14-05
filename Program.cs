// // Abstração // //

using Aula_de_POO_14_05;

// Pessoa pessoa = new Pessoa("Bob" , 20);

// pessoa.Apresentar();

// // Encapsulamento // //

// ContaCorrente contaCorrente = new ContaCorrente();

// contaCorrente.Numero = 11;

// contaCorrente.Depositar(1000);
// contaCorrente.Sacar(500);
// contaCorrente.MostraSaldo();

// Console.ReadKey();

// // // Exercícios // // //

// 1

Celular celular = new Celular();

celular.Marca = "Iphone";
celular.Modelo = "Iphone 11";
celular.Bateria = 80;

Console.WriteLine("Informações do Celular:");

celular.Ligar();
celular.Carregar();
celular.MostraStatus();

// 2

// Filme filme = new Filme();

// filme.Titulo = "Avengers EndGame";
// filme.Genero = "Ficção Cietífica";
// filme.Duracao = 3;

// filme.ExibirInformacoes();
// filme.IniciarFilme();

// 3

// Jogo jogo = new Jogo();

// jogo.Nome = "King Banana";
// jogo.Plataforma = "Celular";
// jogo.Pontuacao = 200.000;

// jogo.Jogar();
// jogo.SalvarProgresso();
// jogo.MostrarPontuacao();

// 4

// Carro carro = new Carro();

// carro.Marca = "Audi";
// carro.Modelo = "Audi Q3";
// carro.VelocidadeAtual = 100;

// carro.Acelerar();
// carro.Frear();
// carro.ExibirVelocidade();

// 5

Aluno aluno = new Aluno();

aluno.Nome = "Vini";
aluno.Nota1 = 7;
aluno.Nota2 = 10;

aluno.AprovadoOuReprovado();

// 6

Retangulo retangulo = new Retangulo();

retangulo.Base = 3.00;
retangulo.Altura = 4.00;

// retangulo.CalcularArea();
// retangulo.CalcularPerimetro();

Console.WriteLine($"A area do retangulo é {retangulo.CalcularArea()}.");
Console.WriteLine($"O perimetro do retangulo é {retangulo.CalcularPerimetro()}.");

// 7

Funcionario funcionario = new Funcionario();

funcionario.Nome = "Vini";
funcionario.Salario = 2000;

funcionario.AumentarSalarioPorcentagem(30);
funcionario.ExibirDados();

// 8

Livro livro = new Livro();

livro.Autor = "Stan Lee";
livro.Titulo = "Avengers";
livro.Disponivel = false;

livro.Emprestar();
livro.Devolver();

// 9

Animal animal = new Animal();

animal.Nome = "Fred";
animal.Especie = "Cachorro";

animal.Nome2 = "Luke";
animal.Especie2 = "Gato";

animal.Som();

// 10

Pedido pedido = new Pedido();

pedido.Numero = 15;
pedido.Produto = "RedBull";
pedido.Quantidade = 5;
pedido.PrecoUnitario = 11.99;

Console.WriteLine($"O valor total é: {pedido.CalcularTotal()}.");

// TESTE