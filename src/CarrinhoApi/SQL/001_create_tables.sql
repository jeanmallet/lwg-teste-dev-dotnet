-- LwgCarrinho — Schema base
-- Idempotente: pode rodar repetidamente sem efeitos colaterais.

IF OBJECT_ID(N'dbo.Carrinhos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Carrinhos (
        Id          INT          IDENTITY(1,1) PRIMARY KEY,
        DataCriacao DATETIME2    NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;

IF OBJECT_ID(N'dbo.Carrinho_Itens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Carrinho_Itens (
        Id            INT            IDENTITY(1,1) PRIMARY KEY,
        CarrinhoId    INT            NOT NULL,
        NomeProduto   NVARCHAR(200)  NOT NULL,
        Quantidade    INT            NOT NULL CONSTRAINT CK_CarrinhoItens_Quantidade CHECK (Quantidade >= 1),
        PrecoUnitario DECIMAL(18,2)  NOT NULL CONSTRAINT CK_CarrinhoItens_PrecoUnitario CHECK (PrecoUnitario > 0),
        CONSTRAINT FK_CarrinhoItens_Carrinhos FOREIGN KEY (CarrinhoId) REFERENCES dbo.Carrinhos(Id)
    );

    CREATE INDEX IX_CarrinhoItens_CarrinhoId ON dbo.Carrinho_Itens(CarrinhoId);
END;
