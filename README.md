# dotnet9-mcp-fakedataprodutos-sqlserver

Implementação em .NET 9 de MCP Server para a geração de dados fake de produtos no padrão brasileiro em bases do SQL Server. Inclui o uso da biblioteca Bogus e de um script do Docker Compose para a montagem do ambiente de testes.



VS Code:



```

{

&nbsp;	"servers": {

&nbsp;		"mcp-sqlserver-canaldotnet": {

&nbsp;			"type": "stdio",

&nbsp;			"command": "mcpsqlserver",

&nbsp;           "args": \[],

&nbsp;           "env": {

&nbsp;               "CONNECTION\_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"

&nbsp;           }

&nbsp;       },

&nbsp;		"mcp-fakedata": {

&nbsp;           "type": "stdio",

&nbsp;           "command": "mcpfakedatasqlserver",

&nbsp;           "args": \[],

&nbsp;           "env": {

&nbsp;               "CONNECTION\_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"

&nbsp;           }

&nbsp;       },

&nbsp;		"mcp-fakedata-produtos": {

&nbsp;           "type": "stdio",

&nbsp;           "command": "C:\\\\DotNet9\\\\mcp-fakedata-produtos\\\\Groffe.MsSql.FakeDataProdutos.McpServer\\\\bin\\\\Debug\\\\net9.0\\\\Groffe.MsSql.FakeDataProdutos.McpServer.exe",

&nbsp;           "args": \[],

&nbsp;           "env": {

&nbsp;               "CONNECTION\_STRING": "Server=localhost;Database=BaseTestesMcp;User Id=sa;Password=SqlServer2025!;TrustServerCertificate=True;"

&nbsp;           }

&nbsp;       }

&nbsp;	},

&nbsp;	"inputs": \[]

}

```

