using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Exercicio6
{
    public class Program
    {
        private static void Main(string[] args)
        {
            // 1. Leitura e criacao das tres colecoes iniciais com LINQ
            // pokemon.csv: id (0), identifier (1), species_id (2), height (3), weight (4), ...
            IEnumerable<(int Id, string Name, int Weight)> pokemon = File
                .ReadAllLines("pokemon.csv")
                .Skip(1)
                .Select(line => line.Split(','))
                .Select(parts => (
                    Id: int.Parse(parts[0]),
                    Name: parts[1],
                    Weight: int.Parse(parts[4])
                ));

            // pokemon_types.csv: pokemon_id (0), type_id (1), slot (2)
            IEnumerable<(int PokemonId, int TypeId)> pokemonTypes = File
                .ReadAllLines("pokemon_types.csv")
                .Skip(1)
                .Select(line => line.Split(','))
                .Select(parts => (
                    PokemonId: int.Parse(parts[0]),
                    TypeId: int.Parse(parts[1])
                ));

            // types.csv: id (0), identifier (1), generation_id (2), damage_class_id (3)
            IEnumerable<(int Id, string Name)> types = File
                .ReadAllLines("types.csv")
                .Skip(1)
                .Select(line => line.Split(','))
                .Select(parts => (
                    Id: int.Parse(parts[0]),
                    Name: parts[1]
                ));

            // 2. Filtrar por peso > 999 e cruzar as tres colecoes com Join()

            // Versão com sintaxe fluente:
            // IEnumerable<string> heavyPokemonWithTypes = pokemon
            //     .Where(p => p.Weight > 7999)
            //     .Join(
            //         pokemonTypes,
            //         p => p.Id,
            //         pt => pt.PokemonId,
            //         (p, pt) => (p.Name, pt.TypeId, p.Weight)
            //     )
            //     .Join(
            //         types,
            //         p => p.TypeId,
            //         t => t.Id,
            //         (p, t) => $"{p.Name} (tipo: {t.Name}, peso: {p.Weight})"
            //     );

            // Versão com expressões de query
            IEnumerable<string> heavyPokemonWithTypes =
                from p in pokemon
                where p.Weight > 7999
                join pt in pokemonTypes on p.Id equals pt.PokemonId
                join t in types on pt.TypeId equals t.Id
                select $"{p.Name} (tipo: {t.Name}, peso: {p.Weight})";

            // 3. Imprimir resultados
            foreach (string entry in heavyPokemonWithTypes)
            {
                Console.WriteLine(entry);
            }
        }
    }
}
