int vidaDragao = 100;

int escolha;

int turno;

int danoGerado;

Console.WriteLine("=== Desafio do Dragão");

Console.WriteLine("voce tem 5 turnos para derrotar a fera!");

for(turno = 1; turno <=5; turno++)
{
    Console.WriteLine("\n-----------------------");
    Console.WriteLine($"turno{turno} | VIDA DO DRGÃO: {vidaDragao} HP");
    Console.WriteLine("[1] ataque com espada");
    Console.WriteLine("[2] lançar magia");
    Console.WriteLine("[3] curar");

    escolha = int.Parse(Console.ReadLine());

    if (escolha == 1)
    {
        danoGerado = 20;
        vidaDragao = vidaDragao - danoGerado;
        Console.WriteLine($"voce golpeou o dragao: {danoGerado} de dano");
    }
    else if(escolha == 2)
    {
      danoGerado = 35;
      vidaDragao = vidaDragao - danoGerado;
      Console.WriteLine($"Magia poderosa! causou: {danoGerado} de dano");
    }
    else
    {
        Console.WriteLine("voce se curou, MAS O DRAGAO RIU DE VOCE");
    }

    if (vidaDragao <= 0)
    {
        Console.WriteLine("o dragao morreu");
        break;
    }


}

if(vidaDragao > 0)
{
    Console.WriteLine("o tempo acabou voce perdeu");
}