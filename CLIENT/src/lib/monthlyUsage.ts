const monthLabel = new Intl.DateTimeFormat('en-GB', { month: 'short', year: 'numeric' });
const readingDate = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium' });

type Reading = { timestamp: number; kwh: number };

export function monthlyUsage(readings: readonly Reading[]) {
    const closingReadings = new Map<number, Reading>();

    for (const reading of readings) {
        const date = new Date(reading.timestamp);
        const month = date.getFullYear() * 12 + date.getMonth();
        closingReadings.set(month, reading);
    }

    const latestReading = readings.at(-1);
    if (!latestReading) return [];

    const latestDate = new Date(latestReading.timestamp);
    const lastMonth = latestDate.getFullYear() * 12 + latestDate.getMonth();

    return Array.from({ length: 20 }, (_, index) => {
        const month = lastMonth - 19 + index;
        const previous = closingReadings.get(month - 1);
        const current = closingReadings.get(month);
        const label = monthLabel.format(new Date(Math.floor(month / 12), month % 12));
        const hasUsage = previous && current && current.kwh >= previous.kwh;

        return {
            month,
            label,
            kwh: hasUsage ? current.kwh - previous.kwh : null,
            period: hasUsage ? readingDate.formatRange(previous.timestamp, current.timestamp) : null,
        };
    });
}
