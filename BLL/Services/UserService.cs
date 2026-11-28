using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using DAL.Data;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private IUserRepository userRepository;
        private IMapper mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            List<User> users = await userRepository.GetUsersAsync();
            return mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto?> GetUserAsync(int id)
        {
            User user = await userRepository.GetUserAsync(id);
            if (user == null)
                return null;
            return mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> AddUserAsync(UserPostDto userDto)
        {
            User user = mapper.Map<User>(userDto);
            await userRepository.AddUserAsync(user);
            return mapper.Map<UserDto>(user);
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDto userDto)
        {
            User user = await userRepository.GetUserAsync(id);
            if (user == null)
                return false;
            mapper.Map(userDto, user);
            await userRepository.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await userRepository.DeleteUserAsync(id);
        }

        public async Task<UserDto?> LoginAsync(UserLoginDto loginDto)
        {
            List<User> users = await userRepository.GetUsersAsync();
            User? found = users.FirstOrDefault(u => u.Email == loginDto.Email && u.Password == loginDto.Password);
            if (found == null)
                return null;
            return mapper.Map<UserDto>(found);
        }
    }
}