using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Order_Module;
using Services.Abstructions.Contracts;
using Shared.DTOs.Order_Dto;

namespace Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<OrderDetailsDto> CreateOrderAsync(CreateOrderDto orderDto)
        {
            var deliveryRepo = _unitOfWork.GetRepository<DeliveryMethod, int>();
            var orderRepo = _unitOfWork.GetRepository<Order, int>();

            var deliveryMethod = await deliveryRepo.GetByIdAsync(orderDto.DeliveryMethodId);
            if (deliveryMethod == null)
                throw new Exception("Invalid delivery method");

            var order = new Order
            {
                UserEmail = orderDto.CustomerEmail,
                DeliveryMethod = deliveryMethod,
                DeliveryMethodId = deliveryMethod.Id,
                ShippingAddress = orderDto.ShippingAddress,
                Items = new List<OrderItem>(),
            };

            await orderRepo.AddAsync(order);
            await _unitOfWork.saveChangesAsync();

            return _mapper.Map<OrderDetailsDto>(order);
        }

        public async Task<IEnumerable<OrderDetailsDto>> GetAllOrdersAsync()
        {
            var repo = _unitOfWork.GetRepository<Order, int>();
            var orders = await repo.GetAllAsync(true);
            return _mapper.Map<IEnumerable<OrderDetailsDto>>(orders);
        }

        public async Task<OrderDetailsDto?> GetOrderByIdAsync(int id)
        {
            var repo = _unitOfWork.GetRepository<Order, int>();
            var order = await repo.GetByIdAsync(id);
            return order == null ? null : _mapper.Map<OrderDetailsDto>(order);
        }

        public async Task<IEnumerable<DeliveryMethodDto>> GetAllDeliveryMethodsAsync()
        {
            var repo = _unitOfWork.GetRepository<DeliveryMethod, int>();
            var methods = await repo.GetAllAsync(true);
            return _mapper.Map<IEnumerable<DeliveryMethodDto>>(methods);
        }
    }
}
