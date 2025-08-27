using Dto_Common_Enteties;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository_Mock
{
    public class CusomerMock : Cust_IDalRepository<CustomerDto>
    {
        public static List<CustomerDto> lc = new List<CustomerDto>();
        static CusomerMock()
        {
            lc.Add(new CustomerDto() { CustId = 1, CustName = "aaa", DateOfBirth = new DateTime(2000 - 06 - 18), Email = "aaa@gmail.com", Phone = "1111111111" });
            lc.Add(new CustomerDto() { CustId = 2, CustName = "bbb", Email = "bbb@gmail.com", Phone = "2222222222" });
            lc.Add(new CustomerDto() { CustId = 3, CustName = "ccc", DateOfBirth = new DateTime(1988 - 10 - 18), Email = "ccc@gmail.com", Phone = "3333333333" });
        }

        public async Task<int> AddAsync(CustomerDto c)
        {
            lc.Add(c);
            return 1;
        }
    }
}
