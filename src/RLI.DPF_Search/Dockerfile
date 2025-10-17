#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled AS base

ARG USERNAME=app

WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0-jammy AS build

ARG USER_NAME
ARG PAT
ARG PKG_SRC
ARG PKG_SRC_NAME
RUN dotnet nuget add source ${PKG_SRC} -n ${PKG_SRC_NAME} -u "${USER_NAME}" -p "${PAT}" --store-password-in-clear-text

COPY . /app

WORKDIR /app/src/RLI.Enterprise.DPF_Lookup

RUN dotnet restore "RLI.Enterprise.DPF_Lookup.csproj"
RUN dotnet build "RLI.Enterprise.DPF_Lookup.csproj" -c Release --no-restore

FROM build AS publish

RUN dotnet publish "RLI.Enterprise.DPF_Lookup.csproj" -c Release -o /app/publish --no-build

FROM base AS final
WORKDIR /app

ENV LC_All=en_US.UTF-8
ENV LANG=en_US.UTF-8
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RLI.Enterprise.DPF_Lookup.dll"]
