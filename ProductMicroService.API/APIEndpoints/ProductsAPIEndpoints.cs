using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerce.ProductMicroService.API.APIEndpoints;

public static class ProductsAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndponits(this IEndpointRouteBuilder builder)
    {
        //getting all products
        builder.MapGet("/api/products", async (IProductService productService) =>
        {
           List<ProductResponse?> products= await productService.GetProducts();
            return Results.Ok(products);
        });
        //searchinf the product based on product id
        builder.MapGet("/api/products/search/product-id/{ProductID:guid}", async (IProductService productService, Guid ProductID) =>
        {
          ProductResponse? productResponse=  await productService.GetProductByConditions(temp => temp.ProductId == ProductID);
           if(productResponse == null)
            {
                return Results.Ok(null);
            }
            return Results.Ok(productResponse);
        });
        //get the product with searchstring
        builder.MapGet("/api/products/search/{SearchString}", async (IProductService productService, string SearchString) =>
        {
            List<ProductResponse?> producyByProductName = 
            await productService.GetProductsByConditions(temp => temp.ProductName.ToLower() != null && temp.ProductName.Contains(SearchString.ToLower()));

            List<ProductResponse?> producyByProducCategory =
           await productService.GetProductsByConditions(temp => temp.Category.ToLower() != null && temp.Category.Contains(SearchString.ToLower()));

            var products = producyByProductName.Union(producyByProducCategory);
            return Results.Ok(products);

        });
        //adding new productc
        builder.MapPost("/api/products", async (IProductService productService,IValidator<ProductAddRequest> productAddRequestValidator,
            ProductAddRequest productAddRequest) =>
        {
           ValidationResult validationResult  =  await productAddRequestValidator.ValidateAsync(productAddRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors= validationResult.Errors.GroupBy(temp => temp.PropertyName).ToDictionary
                (grp => grp.Key, grp => grp.Select(err => err.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }
           var addedproductResponse= await productService.AddProduct(productAddRequest);
            if (addedproductResponse != null)
            {
                return Results.Created($"/api/products/search/product-id/{addedproductResponse.ProductID}", addedproductResponse);
            }
            else

                return Results.Problem("error is adding products");    

        });
        //updating the existing product
        builder.MapPut("/api/products", async (IProductService productService,
            IValidator<ProductUpdateRequest> productUpdateRequestValidator,
        ProductUpdateRequest productupdateRequest) =>
        {
            ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(productupdateRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(temp => temp.PropertyName).ToDictionary
                (grp => grp.Key, grp => grp.Select(err => err.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }
            var updatedproductResponse = await productService.UpdateProduct(productupdateRequest);
            if (updatedproductResponse != null)
            {
                return Results.Ok(updatedproductResponse);
            }
            else

                return Results.Problem("error is updating products");

        });


        ////delete the product
        builder.MapDelete("/api/products/{ProductID:guid}", async (IProductService productService, Guid ProductID) =>
        {
            bool result  = await productService.DeleteProduct(ProductID);
            if (result)
            {
                return Results.Ok(true);
            }
            return Results.Problem("error is Deleting products");
        });

        return builder;
    }
}
