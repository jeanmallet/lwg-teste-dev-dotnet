-- Garante a existência de pelo menos um Carrinho singleton.
-- O escopo do teste prevê um único carrinho global (ver R-1 em spec.md).

IF NOT EXISTS (SELECT 1 FROM dbo.Carrinhos)
BEGIN
    INSERT INTO dbo.Carrinhos DEFAULT VALUES;
END;
