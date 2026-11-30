# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy the project file and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o out

# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create a folder for any static files if needed
EXPOSE 80
EXPOSE 443

# Copy the built files from the build stage
COPY --from=build /app/out .

# Set the environment variable for your API Key
ENV IMMICH_KEY=""

ENTRYPOINT ["dotnet", "immichAir.dll"] 
