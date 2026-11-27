

builder.Services.AddOpenApi();

// Register your other services here

var app = builder.Build();

// Documentation
if (app.Environment.IsDevelopment())
{
    // Built-in OpenAPI JSON
    app.MapOpenApi();

    // Swagger UI consuming built-in OpenAPI JSON
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "My API v1"
        );
    });

    // Scalar consuming the same OpenAPI JSON
    app.MapScalarApiReference();
}
