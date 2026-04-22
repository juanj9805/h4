using historia_usuario_4.Data;
using historia_usuario_4.Services;
using historia_usuario_4.UI;

MySqlDbContext context = new MySqlDbContext();
PetService service = new PetService(context);
Menu menu = new Menu(service);

menu.Run();