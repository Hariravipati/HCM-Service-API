using Authentication;
using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheHRPayAuthenticationService.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TheHRPayAuthenticationService.Interfaces
{
    public interface IMenu
    {
        Task<StandardResponse> InsertAdminMenuItem(MenuItem menuItem);
        Task<StandardResponse> GetAdminMenu();
        Task<StandardResponse> GetMenuTypes();
    }

    public class Menu : IMenu
    {

        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        public Menu(IDapper dapper, IConnectionStringService connectionStringService, IConfiguration config,
            ICustomAuthenticationManager _Authentication)
        {
            _connectionStringService = connectionStringService;
            _dapper = dapper;
            this.Authentication = _Authentication;
            _connectionString = config.GetConnectionString("MasterConnection");
        }

        public async Task<StandardResponse> InsertAdminMenuItem(MenuItem menuItem)
        {
            StandardResponse result = new StandardResponse();
            ErrorClass errorClass = new ErrorClass();

            try
            {
                string sqlQuery = @"
            INSERT INTO navigation_items (id,title, type, translate, icon, hidden, url, classes, exactMatch, [external], target, breadcrumbs, badge_title, badge_type, order_id, parent_id, menutype)
            VALUES (@id,@Title, @Type, @Translate, @Icon, @Hidden, @Url, @Classes, @ExactMatch, @External, @Target, @Breadcrumbs, @BadgeTitle, @BadgeType, @OrderId, @ParentId, @MenuType);
        ";

                var parameters = new DynamicParameters();
                parameters.Add("@id", menuItem.Id);
                parameters.Add("@Title", menuItem.Title);
                parameters.Add("@Type", menuItem.Type);
                parameters.Add("@Translate", menuItem.Translate);
                parameters.Add("@Icon", menuItem.Icon);
                parameters.Add("@Hidden", menuItem.Hidden);
                parameters.Add("@Url", menuItem.Url);
                parameters.Add("@Classes", menuItem.Classes);
                parameters.Add("@ExactMatch", menuItem.ExactMatch);
                parameters.Add("@External", menuItem.External);
                parameters.Add("@Target", menuItem.Target);
                parameters.Add("@Breadcrumbs", menuItem.Breadcrumbs);
                parameters.Add("@BadgeTitle", menuItem.BadgeTitle);
                parameters.Add("@BadgeType", menuItem.BadgeType);
                parameters.Add("@OrderId", menuItem.OrderId);
                parameters.Add("@ParentId", menuItem.ParentId);
                parameters.Add("@MenuType", menuItem.MenuType);

                var rowsAffected = await Task.FromResult(_dapper.Execute(_connectionString, sqlQuery, parameters, CommandType.Text));
                if (rowsAffected > 0)
                {
                    result.status = "200";
                    result.data = "Menu item created successfully.";
                }
                else
                {
                    result.status = "400";
                    errorClass.UserMessage = "Failed to create menu item.";
                    errorClass.Code = "400";
                    errorClass.InternalMessage = "No rows affected.";
                    result.data = errorClass;
                }
            }
            catch (Exception ex)
            {
                result.status = "500";
                errorClass.UserMessage = "Error during menu item creation. Please contact support.";
                errorClass.Code = "500";
                errorClass.InternalMessage = $"Error: {ex.Message}";
                result.data = errorClass;
            }

            return result;
        }

        public async Task<StandardResponse> GetAdminMenu()
        {
            StandardResponse results = new StandardResponse();

            try
            {
                string spSelect = @"
                   ;WITH MenuCTE AS (
                        SELECT 
                            id,
                            title,
                            type,
                            icon,
                            url,
                            classes,
                            target,
                            breadcrumbs,
                            [external],
                            badge_title,
                            badge_type,
                            order_id,
                            parent_id as ParentId,
                            0 AS level
                        FROM navigation_items
                        WHERE parent_id IS NULL

                        UNION ALL

                        SELECT 
                            ni.id,
                            ni.title,
                            ni.type,
                            ni.icon,
                            ni.url,
                            ni.classes,
                            ni.target,
                            ni.breadcrumbs,
                            ni.[external],
                            ni.badge_title,
                            ni.badge_type,
                            ni.order_id,
                            ni.parent_id as ParentId,
                            MenuCTE.level + 1 AS level
                        FROM navigation_items ni
                        INNER JOIN MenuCTE ON ni.parent_id = MenuCTE.id
                    )
                    SELECT *
                    FROM MenuCTE
                    ORDER BY 
                        level,
                        order_id,
                        CASE 
                            WHEN type = 'group' THEN 0 
                            WHEN type = 'collapse' THEN 1 
                            ELSE 2 
                        END,
                        title;

              ";

                // Fetching menu items from the database
                List<MenuItemModel> menuItems = await Task.FromResult(_dapper.GetAll<MenuItemModel>(_connectionString, spSelect, null, CommandType.Text));

                // Build the hierarchical structure
                List<MenuItemModel> list = BuildMenuHierarchy(menuItems, null);

                if (list.Any())
                {
                    results.status = "200";
                    results.data = list;
                }
                else
                {
                    ErrorClass error = new ErrorClass
                    {
                        Code = "404",
                        InternalMessage = "No menu items found for the user!",
                        UserMessage = "No menu items found for the user."
                    };
                    results.status = "404";
                    results.data = error;
                }
            }
            catch (Exception ex)
            {


                results.status = "500";
                results.data = new ErrorClass
                {
                    Code = "500",
                    InternalMessage = ex.Message,
                    UserMessage = "An error occurred while processing your request."
                };
            }

            return results;
        }

        private List<MenuItemModel> BuildMenuHierarchy(List<MenuItemModel> menuItems, string parentId)
        {
            return menuItems
                .Where(item => item.ParentId == parentId)
                .Select(item => new MenuItemModel
                {
                    Id = item.Id,
                    ParentId = item.ParentId,
                    Title = item.Title,
                    Type = item.Type,
                    Url = item.Url,
                    Icon = item.Icon,
                    Children = BuildMenuHierarchy(menuItems, item.Id)
                })
                .ToList();
        }

        public Task<StandardResponse> GetMenuTypes()
        {
            List<MenuTypesModel> types = new List<MenuTypesModel>();
            try 
            { 

            } 
            catch (Exception ex) 
            { 
            }
            throw new NotImplementedException();
        }
    }
}
