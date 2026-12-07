FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["FlowDesk(API)/FlowDesk(API).csproj", "FlowDesk(API)/"]
RUN dotnet restore "FlowDesk(API)/FlowDesk(API).csproj"

COPY . .
RUN dotnet publish "FlowDesk(API)/FlowDesk(API).csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "FlowDesk(API).dll"]