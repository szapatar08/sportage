using exam.Data;
using exam.Interfaces;
using exam.Models;
using exam.Responses;
using exam.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace exam.Services;

public class SpaceService : ISpaceService
{
    private readonly ApplicationDbContext _context;
    public SpaceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<List<SpaceVm>>> GetAllSpacesAsync()
    {
        try
        {
            var spaces = await _context.SportSpaces.ToListAsync();
            List<SpaceVm> data = new List<SpaceVm>();

            foreach (var space in spaces)
            {
                data.Add(new SpaceVm()
                {
                    Id = space.Id,
                    Name = space.Name,
                    Capacity = space.Capacity,
                    Type = space.Type
                });
            }

            return new ServiceResponse<List<SpaceVm>>().Ok(data, "spaces successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<List<SpaceVm>>().Error("Error during getting all spaces, please try again");
        }
    }

    public async Task<ServiceResponse<SpaceVm>> GetSpaceByIdAsync(int id)
    {
        try
        {
            var space = await _context.SportSpaces.FirstOrDefaultAsync(u => u.Id == id);
            SpaceVm data = new SpaceVm()
            {
                Id = space?.Id,
                Name = space?.Name,
                Capacity = space.Capacity,
                Type = space?.Type
            };

            return new ServiceResponse<SpaceVm>().Ok(data, "space successfully retrieved");
        }
        catch (Exception)
        {
            return new ServiceResponse<SpaceVm>().Error("Error during getting space, please try again");
        }
    }

    public async Task<ServiceResponse<SpaceVm>> AddSpaceAsync(SpaceVm space)
    {
        try
        {
            var duplicate = await _context.SportSpaces.FirstOrDefaultAsync(u => u.Name == space.Name);
            if (duplicate == null && space.Capacity > 0)
            {
                await _context.SportSpaces.AddAsync(new SportSpace()
                {
                    Capacity = space.Capacity,
                    Name = space.Name,
                    Type = space.Type
                });
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<SpaceVm>().Ok(space, "Space successfully added");
                }
            }

            return new ServiceResponse<SpaceVm>().Error("Error during adding space");
        }
        catch (Exception)
        {
            return new ServiceResponse<SpaceVm>().Error("Error during adding space");
        }
    }

    public async Task<ServiceResponse<SpaceVm>> UpdateSpaceAsync(SpaceVm space)
    {
        try
        {
            var u = await _context.SportSpaces.FirstOrDefaultAsync(e => e.Id == space.Id && e.Name != space.Name);
            if (u != null && space.Capacity > 0)
            {
                u.Name = space.Name;
                u.Type = space.Type;
                u.Capacity = space.Capacity;
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<SpaceVm>().Ok(space, "space successfully updated");
                }
            }

            return new ServiceResponse<SpaceVm>().Error("Error during updating space");
        }
        catch (Exception)
        {
            return new ServiceResponse<SpaceVm>().Error("Error during updating space");
        }
    }

    public async Task<ServiceResponse<SpaceVm>> DeleteSpaceAsync(int id)
    {
        try
        {
            var u = await _context.SportSpaces.FirstOrDefaultAsync(u => u.Id == id);
            if (u != null)
            {
                _context.SportSpaces.Remove(u);
                var res = await _context.SaveChangesAsync();
                if (res > 0)
                {
                    return new ServiceResponse<SpaceVm>().Ok(null, "space successfully deleted");
                }
            }

            return new ServiceResponse<SpaceVm>().Error("Error during deleting space");
        }
        catch (Exception)
        {
            return new ServiceResponse<SpaceVm>().Error("Error during deleting space");
        }
    }
}