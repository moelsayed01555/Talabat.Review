using Talabat2.Core.Entities;

namespace Talabat2.apis.Helpers
{

    // عملنا الكلاس ده عشان نحدد شكل ال response
    // عشان العميل يعرف احنا في انهي صفحة واي عدد العناصر اللي فيها والعدد الكلي


    public class Pagination<T>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }

        public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Count = count;
            Data = data;
        }
    
    }
}
