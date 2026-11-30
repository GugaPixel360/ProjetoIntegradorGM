
using PiEf.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace PiEf.Models;

public class Adotante
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string TipoUsuario { get; set; } = "Cliente";

    public Adotante(string nome, int idade, string email, string senha = "")
    {
        Nome = nome;
        Idade = idade;
        Email = email;
        Senha = senha;
    }

    public Adotante() { }

    // LISTAR ADOTANTES
    public static async Task<List<Adotante>> ListarAdotantes()
    {
        await using var db = new AppDbContext();

        return await db.Adotantes.ToListAsync();
    }

    // CADASTRAR ADOTANTE
    public static async Task CadastrarAdotante(Adotante adotante)
    {
        await using var db = new AppDbContext();

        db.Adotantes.Add(adotante);

        await db.SaveChangesAsync();
    }

    // EXCLUIR ADOTANTE
    public static async Task ExcluirAdotante(int id)
    {
        await using var db = new AppDbContext();

        var adotante = await db.Adotantes.FindAsync(id);

        if (adotante == null)
        {
            Console.WriteLine("Cliente não encontrado.");
            return;
        }

        db.Adotantes.Remove(adotante);

        await db.SaveChangesAsync();

        Console.WriteLine("Cliente excluído com sucesso!");
    }

    // ATUALIZAR ADOTANTE
    public static async Task AtualizarAdotante(Adotante adotanteAtualizado)
    {
        await using var db = new AppDbContext();

        var adotante = await db.Adotantes.FindAsync(adotanteAtualizado.Id);

        if (adotante == null)
        {
            Console.WriteLine("Cliente não encontrado.");
            return;
        }

        adotante.Nome = adotanteAtualizado.Nome;
        adotante.Idade = adotanteAtualizado.Idade;
        adotante.Email = adotanteAtualizado.Email;

        await db.SaveChangesAsync();

        Console.WriteLine("Cliente atualizado com sucesso!");
    }

    public static async Task<Adotante?> Login(string email, string senha)
    {
        await using var db = new AppDbContext();

        return await db.Adotantes.FirstOrDefaultAsync(
            a => a.Email == email && a.Senha == senha
        );
    }

     
    public static Task<bool> ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Task.FromResult(false);

        email = email.Trim();

        // Não permite espaços no meio do e-mail.
        if (email.Any(char.IsWhiteSpace))
            return Task.FromResult(false);

        int arroba = email.IndexOf('@');

        // Precisa ter texto antes do @ e apenas um @.
        if (arroba <= 0 || arroba != email.LastIndexOf('@'))
            return Task.FromResult(false);

        string usuario = email[..arroba];

        // Não permite pontos consecutivos no usuário.
        if (usuario.Contains("..") || usuario.Length > 64)
            return Task.FromResult(false);

        string padrao = 
            @"^[A-Za-z0-9](?:[A-Za-z0-9._%+-]*[A-Za-z0-9])?@(gmail\.com|hotmail\.com|outlook\.com|yahoo\.com)$";

        bool valido = Regex.IsMatch(
            email,
            padrao,
            RegexOptions.IgnoreCase
        );

        return Task.FromResult(valido);
    }


     public static async Task<bool> ValidarSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
        {
            return false;
        }
 
        bool letra = senha.Any(c => char.IsLetter(c));
        bool num = senha.Any(c => char.IsDigit(c));
        bool carac = senha.Any(c => !char.IsLetterOrDigit(c));
 
        if (senha.Length > 10 || senha.Length < 1)
        {
            return false;    
        }
           
           
        if (!letra && !num && !carac)
        {      
            return false;
        }
 
        return true;
    }

    public static bool ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return false;

        string nomeLimpo = nome.Trim();

        return nomeLimpo.Any(char.IsLetter) &&
            nomeLimpo.All(c =>
                char.IsLetter(c) ||
                char.IsWhiteSpace(c) ||
                c == '-' ||
                c == '\'');
    }
}
