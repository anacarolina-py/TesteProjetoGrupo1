using TesteProjeto;

Farmacia farmacia = new();
string option;
do
{
    Console.WriteLine("1 - Menu Clientes");
    Console.WriteLine("2 - Menu Clientes Restritos");
    Console.WriteLine("3 - Menu Fornecedores");
    Console.WriteLine("4 - Menu Fornecedores Restritos");
    Console.WriteLine("0 - Sair");
    option = Console.ReadLine()!;

    switch (option)
        
    {
        case "1":
            MenuCustomers();
            break;
        case "2":
            MenuRestrictedCustomers();
            break;
        case "3":
            MenuSupplies();
            break;
        case "4":
            MenuRestrictedSupplies();
            break;

        case "0":
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Escolha uma opção válida");
            break;
    }

} while (option != "0");


void MenuCustomers()
{

    string option;
    do
    {
        
        Console.WriteLine("1 - Cadastrar Cliente");
        Console.WriteLine("2 - Exibir Clientes");
        Console.WriteLine("3 - Atualizar Clientes");
        Console.WriteLine("4 - Buscar Clientes");
        Console.WriteLine("0 - Sair");
        option = Console.ReadLine()!;

        switch (option)
        {
            case "1":
                farmacia.AdicionarCliente();
                break;
            case "2":
                
                farmacia.ExibirClientes();
                break;
            case "3":
                
                farmacia.AlterarCliente();
                break;
            case "4":
                Console.WriteLine("Qual o cpf do cliente que deseja buscar?");
                string cpf = Console.ReadLine();
                farmacia.LocalizarCliente(cpf);
                
                break;

            case "0":
                Console.WriteLine("Saindo...");
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }

    } while (option != "0");

}

void MenuSupplies()
{

    string option;
    do
    {
       
        Console.WriteLine("1 - Cadastrar Fornecedor");
        Console.WriteLine("2 - Exibir Fornecedos");
        Console.WriteLine("3 - Atualizar Fornecedor");
        Console.WriteLine("4 - Buscar Fornecedor");
        Console.WriteLine("0 - Sair");
        option = Console.ReadLine()!;

        switch (option)
        {
            case "1":
                farmacia.AdicionarFornecedor();
                break;
            case "2":
                farmacia.ExibirFornecedores();
                break;
            case "3":
                
                farmacia.AlterarFornecedores();
                break;
            case "4":
                Console.WriteLine("Qual o cnpj da empresa que deseja buscar?");
                string cnpj = Console.ReadLine();
                farmacia.LocalizarFornecedor(cnpj);
                Console.WriteLine(cnpj);
                break;

            case "0":
                Console.WriteLine("Saindo...");
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }

    } while (option != "0");

}

void MenuRestrictedCustomers()
{

    string option;
    do
    {
        
        Console.WriteLine("1 - Cadastrar Cliente");
        Console.WriteLine("2 - Exibir Clientes");
        Console.WriteLine("3 - Atualizar Clientes");
        Console.WriteLine("4 - Buscar Clientes");
        Console.WriteLine("0 - Sair");
        option = Console.ReadLine()!;

        switch (option)
        {
            case "1":
             
                farmacia.AdicionarClientesRestritos();
                break;
            case "2":
                
                farmacia.ExibirClientesRestritos();
                break;
            case "3":
               
                farmacia.AlterarClientesRestritos();
                break;
            case "4":
                Console.WriteLine("Qual o cpf do cliente que deseja buscar?");
                string cpf = Console.ReadLine();
                farmacia.LocalizarClientesRestritos(cpf);
                    Console.WriteLine(cpf); 
                break;

            case "0":
                Console.WriteLine("Saindo...");
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }

    } while (option != "0");

}

void MenuRestrictedSupplies()
{

    string option;
    do
    {
        Console.WriteLine("1 - Cadastrar Fornecedor");
        Console.WriteLine("2 - Exibir Fornecedos");
        Console.WriteLine("3 - Atualizar Fornecedor");
        Console.WriteLine("4 - Buscar Fornecedor");
        Console.WriteLine("0 - Sair");
        option = Console.ReadLine()!;

        switch (option)
        {
            case "1":
                
                farmacia.AdicionarFornecedoresRestritos();
                break;
            case "2":
               
                farmacia.ExibirFornecedoresRestritos();
                break;
            case "3":
                
                farmacia.AlterarFornecedoresRestritos();
                break;
            case "4":
                Console.WriteLine("Qual o cnpj da empresa que deseja buscar?");
                string cnpj = Console.ReadLine();
                farmacia.LocalizarFornecedoresRestritos(cnpj);
                Console.WriteLine(cnpj); 
                break;

            case "0":
                Console.WriteLine("Saindo...");
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }

    } while (option != "0");

}