# C# Completo e Profissional

## Descrição
Plataforma: Udemy  
Curso: C# Completo e Profissional  
Professor: Gabriel Artigas Pierri e Danielle da Silva Maciel  
Tipo de ensino: Online  
Carga horária: ~77h

## Conteúdo

### Seção 8 - Coleções do tipo array

#### Aula 38 - Matriz - Array bidimensional

Para se percorrer os elementos de uma matriz, não se usa a propriedade `Length`, porque ela pega o __tamanho__ da  
matriz. Para pegar as dimensões da mesma, usa-se o método `GetLength()`, passando a dimensão (`0` ou `1`) que  
se deseja obter os comprimentos.

Exemplo:
```csharp
int [,] valores = new int[2,2];

for (sbyte i = 0; i < valores.GetLength(0); i++) {
    for (sbyte j = 0; j < valores.GetLength(1); j++) {

        Console.WriteLine("[{0}, {1} => {2}]", i, j, valores[i, j]);

    }
}
```

## Informações

### Seção 12 / Aula 079
A aula 79 é uma continuação da aula 78. Sendo assim, todo o seu conteúdo está na aula 78.

### Seção 13 - Mais sobre métodos / Aula 084...088
Os conteúdos dessas aulas, já foram praticados na aula083, quando criei componentes e  
chamei eventos.

### Seção 14 - Windows Forms App de modo geral / Aula 089...093
Os conteúdos dessas aulas foram para a criação de um único programa, presente na  
aula089.

### Seção 15 - Sistema de Login / Aula 104 ... 107
Os conteúdos dessas aulas foram para criação de um único programa (Sistema de Login),  
presente na aula104.

### Seção 17 - JoKenPo / Aula 122 ... 124
Os conteúdos dessas aulas foram para criação de um único programa (Jogo JoKenPo),  
presente na aula122.
