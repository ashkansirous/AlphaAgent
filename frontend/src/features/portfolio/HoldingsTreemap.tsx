import { ResponsiveTreeMap } from '@nivo/treemap';
import type { Holding } from '../../api/types';

interface Props {
  holdings: Holding[];
}

interface TreemapNode {
  name: string;
  value?: number;
  children?: TreemapNode[];
}

// Each tile is a holding sized by its market value (quantity x mock price).
export function HoldingsTreemap({ holdings }: Props) {
  if (holdings.length === 0) {
    return <p className="empty">No holdings yet — add a ticker to see it on the treemap.</p>;
  }

  const data = toTreemapData(holdings);

  return (
    <div className="treemap">
      <ResponsiveTreeMap
        data={data}
        identity="name"
        value="value"
        valueFormat=" >-$,.2f"
        label={(node) => `${node.id}`}
        labelSkipSize={28}
        leavesOnly
        innerPadding={3}
        borderWidth={0}
        colors={{ scheme: 'blues' }}
        labelTextColor={{ from: 'color', modifiers: [['darker', 2.5]] }}
      />
    </div>
  );
}

function toTreemapData(holdings: Holding[]): TreemapNode {
  return {
    name: 'Portfolio',
    children: holdings.map((holding) => ({ name: holding.ticker, value: holding.marketValue })),
  };
}
