using KaSHop.BLL.Commmon;
using KaSHop.BLL.Settings;
using KaSHop.DAL.DTO.Requet;
using KaSHop.DAL.DTO.Responses;
using KaSHop.DAL.models;
using KaSHop.DAL.Repositories;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KaSHop.BLL
{
    public class ProductService : IProductService
    {
        // ============================================
        // Dependency Injection - Unit of Work
        // ============================================

        private readonly IFileService _fileService;
        private readonly IUnitofWork _unitOfWork;

        public ProductService(
            IFileService fileService,
            IUnitofWork unitOfWork)
        {
            _fileService = fileService;
            _unitOfWork = unitOfWork;
        }

        // ============================================
        // CREATE PRODUCT - إضافة منتج
        // ============================================

        public async Task<Result<bool>> CreateAsync(
            ProductRequest request,
            CancellationToken cancellationToken = default)
        {
            // Validate translations
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(
                    ["Translation must include 'en' and 'ar' exactly once"]);

            // Validate category
            if (!await CategoryExistsAsync(
                request.CategoryId, cancellationToken))
                return Result<bool>.Validation(
                    [$"category with id {request.CategoryId} does not exist"]);

            // Validate main image
            if (request.MainImage is null)
                return Result<bool>.Validation(
                    ["Main Image is required"]);

            // Upload image
            var ImageName = await _fileService.UploadAsync(
                request.MainImage, cancellationToken);

            if (ImageName is null)
                return Result<bool>.Validation(
                    ["image must be jpg,jpeg,png or webp and less 2MB"]);

            // Map DTO to Entity
            var product = request.Adapt<Product>();
            product.MainImage = ImageName;

            try
            {
                // Add product
                await _unitOfWork.Products.CreateAsync(
                    product, cancellationToken);

                // Save changes
                await _unitOfWork.SaveChangeAsync(
                    cancellationToken);
            }
            catch
            {
                // Delete uploaded image if saving fails
                _fileService.Delete(ImageName);
                throw;
            }

            return Result<bool>.Success(true);
        }

        // ============================================
        // GET ALL PRODUCTS - جلب جميع المنتجات
        // ============================================

        public async Task<List<ProductResponse>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var products = await _unitOfWork.Products.GetAllAsync(
                includes:
                [
                    p => p.Translations,
                    p => p.Category.Translations
                ],
                cancellationToken: cancellationToken
            );

            return products.Adapt<List<ProductResponse>>();
        }

        // ============================================
        // GET PRODUCT BY ID - جلب منتج معين
        // ============================================

        public async Task<Result<ProductResponse?>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var product = await _unitOfWork.Products.GetOneAsync(
                filter: p => p.Id == id,
                includes:
                [
                    p => p.Translations,
                    p => p.Category.Translations
                ],
                cancellationToken: cancellationToken
            );

            if (product is null)
            {
                return Result<ProductResponse?>.NotFound(
                    ["Product Not Found"]);
            }

            return Result<ProductResponse?>.Success(
                product.Adapt<ProductResponse>());
        }

        // ============================================
        // UPDATE PRODUCT - تعديل منتج
        // ============================================

        public async Task<Result<bool>> UpdateAsync(
            int Id,
            ProductRequest request,
            CancellationToken cancellationToken = default)
        {
            // Validate translations
            if (!AreTranslationsValid(request.Translations))
                return Result<bool>.Validation(
                    ["Translation must include 'en' and 'ar' exactly once"]);

            // Validate category
            if (!await CategoryExistsAsync(
                request.CategoryId, cancellationToken))
                return Result<bool>.Validation(
                    [$"category with id {request.CategoryId} does not exist"]);

            // Find product
            var product = await _unitOfWork.Products.GetOneAsync(
                filter: c => c.Id == Id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (product is null)
                return Result<bool>.NotFound(
                    ["Product Not Found"]);

            // Extract translated names
            var names = request.Translations
                .Select(t => t.Name.ToLower())
                .ToList();

            // Check duplicate product names
            var duplicate = await _unitOfWork.Products.GetOneAsync(
                filter: c => c.Id != Id &&
                    c.Translations.Any(
                        t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );

            if (duplicate is not null)
            {
                return Result<bool>.Conflict(
                    ["A product with this name already exists"]);
            }

            // Image management
            string? oldImage = null;
            string? newImage = null;

            if (request.MainImage is not null)
            {
                newImage = await _fileService.UploadAsync(
                    request.MainImage, cancellationToken);

                if (newImage is null)
                    return Result<bool>.Validation(
                        ["image must be jpg,jpeg,png or webp and less 2MB"]);

                oldImage = product.MainImage;
                product.MainImage = newImage;
            }

            // Update product properties
            product.Price = request.Price;
            product.Discount = request.Discount;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;

            // Update translations
            foreach (var translation in request.Translations)
            {
                var existingTranslation = product.Translations
                    .FirstOrDefault(
                        t => t.Language == translation.Language);

                if (existingTranslation is not null)
                {
                    existingTranslation.Name = translation.Name;
                }
                else
                {
                    product.Translations.Add(
                        new ProductTranslation
                        {
                            Name = translation.Name,
                            Language = translation.Language
                        });
                }
            }

            try
            {
                // Update product - Synchronous
                _unitOfWork.Products.Update(product);

                // Save changes
                await _unitOfWork.SaveChangeAsync(
                    cancellationToken);
            }
            catch
            {
                // Delete new image if saving fails
                if (newImage is not null && newImage != oldImage)
                {
                    _fileService.Delete(newImage);
                }

                throw;
            }

            // Delete old image after successful saving
            if (oldImage is not null && oldImage != newImage)
            {
                _fileService.Delete(oldImage);
            }

            return Result<bool>.Success(true);
        }

        // ============================================
        // DELETE PRODUCT - حذف منتج
        // ============================================

        public async Task<Result<bool>> DeleteAsync(
            int Id,
            CancellationToken cancellationToken = default)
        {
            // Find product
            var product = await _unitOfWork.Products.GetOneAsync(
                filter: p => p.Id == Id,
                cancellationToken: cancellationToken
            );

            if (product is null)
            {
                return Result<bool>.NotFound(
                    ["Product Not Found"]);
            }

            var imageName = product.MainImage;

            // Remove product - Synchronous
            _unitOfWork.Products.Remove(product);

            // Save changes
            await _unitOfWork.SaveChangeAsync(
                cancellationToken);

            // Delete product image after successful saving
            if (!string.IsNullOrWhiteSpace(imageName))
            {
                _fileService.Delete(imageName);
            }

            return Result<bool>.Success(true);
        }

        // ============================================
        // CHECK CATEGORY - التحقق من وجود التصنيف
        // ============================================

        private async Task<bool> CategoryExistsAsync(
            int categoryId,
            CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id == categoryId,
                cancellationToken: cancellationToken
            );

            return category is not null;
        }

        // ============================================
        // VALIDATE TRANSLATIONS - التحقق من الترجمات
        // ============================================

        private static bool AreTranslationsValid(
            List<ProductTranslationRequest> translations)
        {
            // Check if translations are empty
            if (translations is null || translations.Count == 0)
            {
                return false;
            }

            // Check empty names and languages
            if (translations.Any(t =>
                t is null ||
                string.IsNullOrWhiteSpace(t.Name) ||
                string.IsNullOrWhiteSpace(t.Language)))
            {
                return false;
            }

            // Extract languages
            var languages = translations
                .Select(x => x.Language)
                .ToList();

            // Prevent duplicate languages
            if (languages.Distinct().Count() != languages.Count)
            {
                return false;
            }

            // Check supported languages
            return languages.Count ==
                   SupportedLanguages.Languages.Length
                && SupportedLanguages.Languages.All(
                    lang => languages.Contains(lang));
        }
    }
}