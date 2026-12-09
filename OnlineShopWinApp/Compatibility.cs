using System.Collections.Generic;
using System.Linq;

namespace PCBuilder
{
    public static class Compatibility
    {
        public static string Check(basepart_ part, List<basepart_> selected)
        {
            // деталь того же типа будет заменена, поэтому её не учитываем
            var all = selected.Where(x => x.parttypeid != part.parttypeid).ToList();
            all.Add(part);

            var cpu = all.Select(x => x.cpu_).FirstOrDefault(x => x != null);
            var board = all.Select(x => x.motherboard_).FirstOrDefault(x => x != null);
            var cooler = all.Select(x => x.processorcooler_).FirstOrDefault(x => x != null);
            var ram = all.Select(x => x.ram_).FirstOrDefault(x => x != null);
            var pcCase = all.Select(x => x.case_).FirstOrDefault(x => x != null);
            var gpu = all.Select(x => x.gpu_).FirstOrDefault(x => x != null);
            var psu = all.Select(x => x.powersupply_).FirstOrDefault(x => x != null);

            if (cpu != null && board != null && cpu.socketid != board.socketid)
                return "Сокет процессора (" + cpu.socket_.name + ") не совпадает с сокетом материнской платы (" + board.socket_.name + ").";

            if (cpu != null && cooler != null && !cooler.socketprocessorcooler_.Any(x => x.socketid == cpu.socketid))
                return "Кулер не поддерживает сокет процессора (" + cpu.socket_.name + ").";

            if (board != null && cooler != null && !cooler.socketprocessorcooler_.Any(x => x.socketid == board.socketid))
                return "Кулер не поддерживает сокет материнской платы (" + board.socket_.name + ").";

            if (board != null && pcCase != null && !pcCase.boardformfactorcase_.Any(x => x.formfactorid == board.formfactorid))
                return "Корпус не поддерживает форм-фактор материнской платы (" + board.formfactor_.name + ").";

            if (board != null && ram != null && board.memorytypeid != ram.memorytypeid)
                return "Тип памяти (" + ram.memorytype_.name + ") не подходит к материнской плате (" + board.memorytype_.name + ").";

            if (gpu != null && psu != null && gpu.recommendpower.HasValue && psu.power < gpu.recommendpower.Value)
                return "Блок питания на " + psu.power + " Вт слабее, чем рекомендуется для видеокарты (" + gpu.recommendpower + " Вт).";

            return null;
        }
    }
}