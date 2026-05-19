# Validador de CNPJ Alfanumérico

## Sobre o projeto

Este projeto foi desenvolvido em C# com o objetivo de adaptar a validação de CNPJ para atender à nova regulamentação da Receita Federal, que passa a permitir a utilização de caracteres alfanuméricos no CNPJ.

A aplicação realiza:

- Validação de CNPJ alfanumérico
- Cálculo dos dígitos verificadores (DV)
- Tratamento e normalização dos caracteres
- Compatibilidade com o novo padrão definido pela Receita Federal

O projeto surgiu inicialmente em um contexto corporativo e posteriormente foi trazido para estudo, documentação e compartilhamento no GitHub.

---

## Contexto

Com a atualização das regras do Cadastro Nacional da Pessoa Jurídica (CNPJ), a Receita Federal passou a permitir o uso de letras e números na composição do identificador das empresas.

Essa alteração exige adaptações em sistemas legados que anteriormente aceitavam apenas valores numéricos, principalmente em validações, máscaras, banco de dados e regras de negócio.

---

## Regra utilizada

O cálculo dos dígitos verificadores foi implementado com base na documentação oficial disponibilizada pela Receita Federal:

- Manual oficial da Receita Federal: https://www.gov.br/receitafederal/pt-br/centrais-de-conteudo/publicacoes/documentos-tecnicos/cnpj/manual-dv-cnpj.pdf/view

A implementação segue a lógica oficial apresentada no documento técnico.

---

##  Tecnologias utilizadas

- C#
- .NET
- Windows Forms

---

##  Funcionalidades

- Remoção de caracteres inválidos
- Conversão e tratamento de caracteres alfanuméricos
- Validação completa dos dígitos verificadores
- Compatibilidade com CNPJ tradicional e novo formato alfanumérico
- Tratamento de entradas inválidas

---

## Exemplo

```txt
12ABC34501DE35
```

A aplicação realiza automaticamente o cálculo e validação dos dígitos verificadores conforme as regras oficiais da Receita Federal.

---

##  Objetivo

O principal objetivo deste projeto é servir como referência para desenvolvedores que precisem adaptar sistemas à nova estrutura do CNPJ alfanumérico.

---

## ⚠️ Observação

Este projeto possui finalidade educacional e de estudo sobre a adaptação de sistemas para o novo padrão de CNPJ definido pela Receita Federal.
