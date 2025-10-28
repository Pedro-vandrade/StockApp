using System.ComponentModel.DataAnnotations;

namespace StockApp.Models
{
    public class Client
    {

        public int ClientId { get; set; }

        public string Name { get; set; }

        /*[Required(ErrorMessage = "O tipo de cliente é obrigatório.")]
        [StringLength(2)] // 'PF' ou 'PJ*/
        public string TipoCliente { get; set; }

        public string DocumentInfo { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }




    }
}
