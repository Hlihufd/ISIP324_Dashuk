using System.Linq;

namespace PCBuilder
{
    public partial class basepart_
    {
        public string PriceText
        {
            get { return price.ToString("N0") + " руб"; }
        }

        // Характеристики в зависимости от типа комплектующего
        public string Specs
        {
            get
            {
                if (cpu_ != null)
                {
                    string igpu = cpu_.igpu_ != null ? cpu_.igpu_.name : "нет";
                    return $"Сокет: {cpu_.socket_.name}\n" +
                           $"Ядер: {cpu_.numberofcores}\n" +
                           $"Частота: {cpu_.basecorefrequency} - {cpu_.maxcorefrequency} ГГц\n" +
                           $"Кэш L3: {cpu_.cachel3} МБ\n" +
                           $"Тепловыделение: {cpu_.thermalpower} Вт\n" +
                           $"Встроенная графика: {igpu}";
                }

                if (gpu_ != null)
                {
                    string connectors = string.Join(", ", gpu_.videoconnectorgpu_.Select(x => x.videoconnector_.name));
                    string power = gpu_.recommendpower.HasValue ? gpu_.recommendpower + " Вт" : "не указан";
                    return $"Интерфейс: {gpu_.gpuinterface_.name}\n" +
                           $"Частота чипа: {gpu_.chipfrequency} МГц\n" +
                           $"Видеопамять: {gpu_.videomemory} ГБ, шина {gpu_.memorybus} бит\n" +
                           $"Разъёмы: {connectors}\n" +
                           $"Рекомендуемый блок питания: {power}";
                }

                if (ram_ != null)
                {
                    return $"Тип: {ram_.memorytype_.name}\n" +
                           $"Объём: {ram_.capacity} ГБ ({ram_.count} шт.)\n" +
                           $"Частота: {ram_.ghz} МГц\n" +
                           $"Тайминги: {ram_.timings}";
                }

                if (motherboard_ != null)
                {
                    return $"Сокет: {motherboard_.socket_.name}\n" +
                           $"Форм-фактор: {motherboard_.formfactor_.name}\n" +
                           $"Память: {motherboard_.memorytype_.name}, слотов: {motherboard_.memoryslots}\n" +
                           $"Слотов PCI: {motherboard_.pcislots}, SATA: {motherboard_.sataports}, USB: {motherboard_.usbports}";
                }

                if (case_ != null)
                {
                    string formFactors = string.Join(", ", case_.boardformfactorcase_.Select(x => x.formfactor_.name));
                    return $"Типоразмер: {case_.casesize_.name}\n" +
                           $"Поддерживаемые платы: {formFactors}\n" +
                           $"Слотов расширения: {case_.expansionslots}\n" +
                           $"Вентиляторов: {case_.fans}";
                }

                if (powersupply_ != null)
                {
                    return $"Мощность: {powersupply_.power} Вт\n" +
                           $"Вентилятор: {powersupply_.fandimension_.name}\n" +
                           $"Сертификат: {powersupply_.certificate_.name}";
                }

                if (processorcooler_ != null)
                {
                    string sockets = string.Join(", ", processorcooler_.socketprocessorcooler_.Select(x => x.socket_.name));
                    return $"Сокеты: {sockets}\n" +
                           $"Вентилятор: {processorcooler_.fandimension_.name}\n" +
                           $"Тепловых трубок: {processorcooler_.heatpipes}\n" +
                           $"Скорость: {processorcooler_.minspeed} - {processorcooler_.maxspeed} об/мин\n" +
                           $"Шум: {processorcooler_.noiselevel} дБ";
                }

                if (storagedevice_ != null)
                {
                    string text = $"Тип: {storagedevice_.storagedevicetype_.name}\n" +
                                  $"Интерфейс: {storagedevice_.storagedeviceinterface_.name}\n" +
                                  $"Объём: {storagedevice_.capacity} ГБ";

                    if (storagedevice_.ssd_ != null)
                        text += $"\nРесурс записи: {storagedevice_.ssd_.tbw} TBW";
                    if (storagedevice_.hdd_ != null)
                        text += $"\nСкорость вращения: {storagedevice_.hdd_.rotationspeed} об/мин";

                    return text;
                }

                return "";
            }
        }
    }
}