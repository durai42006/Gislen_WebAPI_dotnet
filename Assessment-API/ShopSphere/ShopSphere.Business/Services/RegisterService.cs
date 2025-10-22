using AutoMapper;
using Microsoft.EntityFrameworkCore.Internal;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly IMapper _mapper;
        private readonly IGenericRepository<User> _userRepository;

        public RegisterService(IMapper mapper, IGenericRepository<User> userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
        }

        public async Task<string> Register(RegisterDTO registerDTO)
        {
            var user = _mapper.Map<User>(registerDTO);

            await _userRepository.AddAsync(user);

            Console.WriteLine("Loading");

            //await _userRepository.Save();

            

            return "Successfully Created";
        }
    }
}
