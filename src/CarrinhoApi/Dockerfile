FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Directory.Build.props vive na raiz e é descoberto pelo MSBuild via walk-up.
# Sem este COPY, o <CodePage>65001</CodePage> não é aplicado e strings
# acentuadas (sem BOM) viram mojibake na imagem final.
COPY Directory.Build.props ./
COPY ["src/CarrinhoApi/CarrinhoApi.csproj", "src/CarrinhoApi/"]
RUN dotnet restore "src/CarrinhoApi/CarrinhoApi.csproj"

COPY src/CarrinhoApi/ src/CarrinhoApi/
WORKDIR /src/src/CarrinhoApi
RUN dotnet publish "CarrinhoApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
ENTRYPOINT ["dotnet", "CarrinhoApi.dll"]
