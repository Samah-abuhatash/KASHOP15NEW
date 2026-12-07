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
    public class CategoryService : ICategoryService
    {
        // ============================================
        // Dependency Injection - Unit of Work
        // ============================================

        private readonly IUnitofWork _unitOfWork;

        public CategoryService(IUnitofWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ============================================
        // CREATE CATEGORY - إضافة تصنيف جديد
        // ============================================

        public async Task<Result<bool>> CreateAsync(
            CategoryRequest request,
            CancellationToken cancellationToken = default)
        {
            // Validate translations
            if (!AreTranslationsValid(request.Translations))
            {
                return Result<bool>.Validation(
                    ["Translation must include 'en' and 'ar' exactly once"]);
            }

            // Extract translated names
            var names = request.Translations
                .Select(t => t.Name.ToLower())
                .ToList();

            // Check duplicate category names
            var existing = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Translations.Any(
                    t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );

            if (existing is not null)
            {
                return Result<bool>.Conflict(
                    ["a category with this name already exists"]);
            }

            // Map DTO to Entity
            var category = request.Adapt<Category>();

            // Add category
            await _unitOfWork.Categories.CreateAsync(
                category, cancellationToken);

            // Save changes using Unit of Work
            await _unitOfWork.SaveChangeAsync(cancellationToken);

            return Result<bool>.Success(true);
        }

        // ============================================
        // GET ALL CATEGORIES - جلب جميع التصنيفات
        // ============================================

        public async Task<List<CategoryResponse>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var categories = await _unitOfWork.Categories.GetAllAsync(
                includes: [c => c.Translations],
                cancellationToken: cancellationToken
            );

            return categories.Adapt<List<CategoryResponse>>();
        }

        // ============================================
        // GET CATEGORY BY ID - جلب تصنيف حسب المعرف
        // ============================================

        public async Task<Result<CategoryResponse?>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                cancellationToken: cancellationToken
            );

            if (category is null)
            {
                return Result<CategoryResponse?>.NotFound(
                    ["Category Not Found"]);
            }

            return Result<CategoryResponse?>.Success(
                category.Adapt<CategoryResponse>());
        }

        // ============================================
        // UPDATE CATEGORY - تعديل تصنيف
        // ============================================

        public async Task<Result<bool>> UpdateAsync(
            int Id,
            CategoryRequest request,
            CancellationToken cancellationToken = default)
        {
            // Validate translations
            if (!AreTranslationsValid(request.Translations))
            {
                return Result<bool>.Validation(
                    ["Translation must include 'en' and 'ar' exactly once"]);
            }

            // Find category
            var category = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id == Id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (category is null)
            {
                return Result<bool>.NotFound(
                    ["Category Not Found"]);
            }

            // Extract translated names
            var names = request.Translations
                .Select(t => t.Name.ToLower())
                .ToList();

            // Check duplicates excluding current category
            var duplicate = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id != Id &&
                    c.Translations.Any(
                        t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );

            if (duplicate is not null)
            {
                return Result<bool>.Conflict(
                    ["a category with this name already exists"]);
            }

            // Update category status
            category.Status = request.Status;

            // Update translations
            foreach (var translation in request.Translations)
            {
                var existing = category.Translations
                    .FirstOrDefault(
                        t => t.Language == translation.Language);

                if (existing is not null)
                {
                    existing.Name = translation.Name;
                }
                else
                {
                    category.Translations.Add(
                        new CategoryTranslation
                        {
                            Name = translation.Name,
                            Language = translation.Language
                        });
                }
            }

            // Update category - Synchronous
            _unitOfWork.Categories.Update(category);

            // Save changes using Unit of Work
            await _unitOfWork.SaveChangeAsync(cancellationToken);

            return Result<bool>.Success(true);
        }

        // ============================================
        // DELETE CATEGORY - حذف تصنيف
        // ============================================

        public async Task<Result<bool>> DeleteAsync(
            int Id,
            CancellationToken cancellationToken = default)
        {
            // Find category
            var category = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id == Id,
                cancellationToken: cancellationToken
            );

            if (category is null)
            {
                return Result<bool>.NotFound(
                    ["Category Not Found"]);
            }

            // Check if category has products
            var hasProducts = await _unitOfWork.Categories.GetOneAsync(
                filter: c => c.Id == Id && c.Products.Any(),
                cancellationToken: cancellationToken
            );

            if (hasProducts is not null)
            {
                return Result<bool>.Conflict(
                    ["can't delete category that has products"]);
            }

            // Remove category - Synchronous
            _unitOfWork.Categories.Remove(category);

            // Save changes using Unit of Work
            await _unitOfWork.SaveChangeAsync(cancellationToken);

            return Result<bool>.Success(true);
        }

        // ============================================
        // VALIDATE TRANSLATIONS - التحقق من الترجمات
        // ============================================

        private static bool AreTranslationsValid(
            List<CategoryTranslationRequest> translations)
        {
            if (translations is null || translations.Count == 0)
            {
                return false;
            }

            // Check empty names and languages
            if (translations.Any(t =>
                string.IsNullOrWhiteSpace(t.Name) ||
                string.IsNullOrWhiteSpace(t.Language)))
            {
                return false;
            }

            // Extract language codes
            var languages = translations
                .Select(x => x.Language)
                .ToList();

            // Prevent duplicate languages
            if (languages.Distinct().Count() != languages.Count)
            {
                return false;
            }

            // Ensure all supported languages exist
            return languages.Count ==
                   SupportedLanguages.Languages.Length
                && SupportedLanguages.Languages.All(
                    lang => languages.Contains(lang));
        }
    }
}