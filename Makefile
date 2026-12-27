.DEFAULT_GOAL := build
.PHONY: build run test format lint

build:
	dotnet build AIExperts.sln

run:
	dotnet run --project AIExperts.Web/AIExperts.Web.csproj

test:
	dotnet test AIExperts.sln

format:
	dotnet format AIExperts.sln --verify-no-changes

lint: format
	dotnet test AIExperts.sln --filter FullyQualifiedName~ArchitectureTests
