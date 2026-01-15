

using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.Repositories;
using eCommerce.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace eCommerce.BusinessLogicLayer.Services;

public class ProductServices : IProductService
{
    private readonly IValidator<ProductAddRequest> _productaddrequestValidator;

    private readonly IValidator<ProductUpdateRequest> _productUpdateValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository _productsRepository;

    public ProductServices(IValidator<ProductAddRequest> productAddRequestValidator,
        IValidator<ProductUpdateRequest> productUpdateValidator,
        IMapper mapper,
        IProductsRepository productsRepository)
    {

        _productaddrequestValidator = productAddRequestValidator;
        _productUpdateValidator = productUpdateValidator;
        _mapper = mapper;
        _productsRepository = productsRepository;

    }
    public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
    {
        if(productAddRequest == null)
        {
            throw new ArgumentNullException(nameof(productAddRequest));
        }
      ValidationResult validationResult= await _productaddrequestValidator.ValidateAsync(productAddRequest);
        if (!validationResult.IsValid)
        {
           string errors= string.Join(",", validationResult.Errors.Select(temp => temp.ErrorMessage));
            throw new ArgumentException(errors);
        }
       Product productInput= _mapper.Map<Product>(productAddRequest);
        Product? addedProduct = await _productsRepository.AddProduct(productInput);
        if (addedProduct == null)
        {
            return null;
        }


       ProductResponse addedproductResponse= _mapper.Map<ProductResponse>(addedProduct);
        return addedproductResponse;

    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
      Product? productResult= await _productsRepository.GetProductByCondition(temp => temp.ProductId == productID);
        if (productResult == null)
        {
            return false;

        }
      bool deleteproductID= await _productsRepository.DeleteProduct(productID);
        return deleteproductID;

    }

    public async Task<ProductResponse?> GetProductByConditions(Expression<Func<Product, bool>> conditionExpression)
    {
        Product? productResult= await _productsRepository.GetProductByCondition(conditionExpression);
        if (productResult == null)
        {
            return null;
        }
        ProductResponse productResponse1 = _mapper.Map<ProductResponse>(productResult);
        return productResponse1;
    }

    public async Task<List<ProductResponse?>> GetProducts()
    {
        IEnumerable<Product?> productResult = await _productsRepository.GetProducts();
       
        IEnumerable<ProductResponse?> productResponse1 = _mapper.Map<IEnumerable<ProductResponse>>(productResult);
        return productResponse1.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByConditions(
    Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<Product?> productResult =
            await _productsRepository.GetProductsByCondition(conditionExpression);

        IEnumerable<ProductResponse?> finalproductresponse =_mapper.Map<IEnumerable<ProductResponse>>(productResult);
        return finalproductresponse.ToList();
    }


    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
    {
      Product? existinfProduct= await _productsRepository.GetProductByCondition(temp => temp.ProductId == productUpdateRequest.ProductID);
        if (existinfProduct == null)
        {
            throw new ArgumentException("Invalid Product ID");
        }

        ValidationResult validationResult = await _productUpdateValidator.ValidateAsync(productUpdateRequest);
        if (!validationResult.IsValid)
        {
            string errors = string.Join(",", validationResult.Errors.Select(temp => temp.ErrorMessage));
            throw new ArgumentException(errors);
        }
        Product productInput = _mapper.Map<Product>(productUpdateRequest);
        Product? updateProduct = await _productsRepository.UpdateProduct(productInput);
        
        ProductResponse? updatedproductResponse = _mapper.Map<ProductResponse>(updateProduct);
        return updatedproductResponse;


    }
}
