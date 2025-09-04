# dotnet9-mcp-fakedataprodutos-sqlserver

Implementação em .NET 9 de MCP Server para a geração de dados fake de produtos no padrão brasileiro em bases do SQL Server. Inclui o uso da biblioteca Bogus e de um script do Docker Compose para a montagem do ambiente de testes.



VS Code:



```json
{
	"servers": {
		"mcp-sqlserver-canaldotnet": {
			"type": "stdio",
			"command": "mcpsqlserver",
            "args": [],
            "env": {
                "CONNECTION_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"
            }
        },
		"mcp-fakedata": {
            "type": "stdio",
            "command": "mcpfakedatasqlserver",
            "args": [],
            "env": {
                "CONNECTION_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"
            }
        },
		"mcp-fakedata-produtos": {
            "type": "stdio",
            "command": "C:\\DotNet9\\mcp-fakedata-produtos\\Groffe.MsSql.FakeDataProdutos.McpServer\\bin\\Debug\\net9.0\\Groffe.MsSql.FakeDataProdutos.McpServer.exe",
            "args": [],
            "env": {
                "CONNECTION_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"
            }
        }
	},
	"inputs": []
}
```

