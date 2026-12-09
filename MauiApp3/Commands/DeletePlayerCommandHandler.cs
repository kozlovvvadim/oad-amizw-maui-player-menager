using MauiApp3.Data;

namespace MauiApp3.Commands
{
    public class DeletePlayerCommandHandler
    {
        private readonly PlayerRepository _playerRepository;

        public DeletePlayerCommandHandler(PlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        public bool Handle(DeletePlayerCommand command)
        {
            var player = _playerRepository.Players.FirstOrDefault(player => player.Id == command.Id);
            if (player is null)
            {
                return false;
            }

            _playerRepository.Players.Remove(player);
            return true;
        }
    }
}
