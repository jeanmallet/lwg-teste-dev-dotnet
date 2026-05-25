FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY ["src/CarrinhoWeb/CarrinhoWeb.csproj", "src/CarrinhoWeb/"]
RUN dotnet restore "src/CarrinhoWeb/CarrinhoWeb.csproj"

COPY src/CarrinhoWeb/ src/CarrinhoWeb/
WORKDIR /src/src/CarrinhoWeb
RUN dotnet publish "CarrinhoWeb.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CarrinhoWeb.dll"]
