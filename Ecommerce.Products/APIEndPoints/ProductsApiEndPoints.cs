using Entities.Dto;
using FluentValidation;
using FluentValidation.Results;
using Service.Interfaces;


namespace Ecommerce.Products.APIEndPoints
{
    public static class ProductsApiEndPoints
    {
        public static IEndpointRouteBuilder MapProductApiEndPoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", async (IProductService productService) =>
            {
                var products = await productService.GetAllProductsAsync();
                return Results.Ok(products);
            });

            app.MapGet("/api/products/{productUniqueId:guid}", async (Guid productUniqueId,
                IProductService productService) =>
            {
                var product = await productService.GetProductByUniqueId(productUniqueId);
                return product != null ? Results.Ok(product) : Results.NotFound();
            });


            app.MapPost("/api/products", async (
                IValidator<ProductAddRequestDto> productAddRequestValidator,
                ProductAddRequestDto productDto, IProductService productService) =>
            {
                ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(productDto);

                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => new
                    {
                        Field = e.PropertyName,
                        Error = e.ErrorMessage
                    });

                    return Results.BadRequest(new
                    {
                        Message = "Validation failed.",
                        Errors = errors
                    });
                }

                var newProduct = await productService.AddProductAsync(productDto);
                return Results.Created($"/api/products/{newProduct.ProductUniqueId}", newProduct);
            });



            app.MapGet("/api/products/filter", async ([AsParameters]ProductFilterRequestDto filter, 
                IProductService productService) =>
            {
                var filteredProducts = await productService.GetAllProductsByConditionAsync(filter);
                return Results.Ok(filteredProducts);
            });


            app.MapPut("/api/products/{productUniqueId:guid}", async (Guid productUniqueId, ProductAddRequestDto productDto, IProductService productService) =>
            {
                var updatedProduct = await productService.UpdateProductAsync(productUniqueId, productDto);
                return updatedProduct != null ? Results.Ok(updatedProduct) : Results.NotFound();
            });

            app.MapDelete("/api/products/{productUniqueId:guid}", async (Guid productUniqueId, IProductService productService) =>
            {
                var isDeleted = await productService.DeleteProductAsync(productUniqueId);
                return isDeleted ? Results.NoContent() : Results.NotFound();
            });

            return app;
        }
    }
}
