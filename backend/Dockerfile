FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY VisaConsultation.sln .
COPY src/VisaConsultation.Domain/VisaConsultation.Domain.csproj src/VisaConsultation.Domain/
COPY src/VisaConsultation.Application/VisaConsultation.Application.csproj src/VisaConsultation.Application/
COPY src/VisaConsultation.Infrastructure/VisaConsultation.Infrastructure.csproj src/VisaConsultation.Infrastructure/
COPY src/VisaConsultation.Api/VisaConsultation.Api.csproj src/VisaConsultation.Api/
COPY tests/VisaConsultation.Tests/VisaConsultation.Tests.csproj tests/VisaConsultation.Tests/
RUN dotnet restore src/VisaConsultation.Api/VisaConsultation.Api.csproj

COPY . .
RUN dotnet publish src/VisaConsultation.Api/VisaConsultation.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "VisaConsultation.Api.dll"]
