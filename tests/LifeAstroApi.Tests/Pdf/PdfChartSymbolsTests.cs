using System;
using LifeAstroApi.Pdf;
using LifeAstroApi.Pdf.Templates;
using Xunit;

namespace LifeAstroApi.Tests.Pdf
{
    /// <summary>The chart symbols after a planet label and the legend under the Brihad charts (Node's chart-symbols test).</summary>
    public class PdfChartSymbolsTests
    {
        private static Js Planet(string label, params (string Key, Js Value)[] flags)
        {
            var props = new JsMember[flags.Length + 2];
            props[0] = Js.Prop("label", Js.S(label));
            props[1] = Js.Prop("house", Js.N(1));
            for (int i = 0; i < flags.Length; i++)
            {
                props[i + 2] = Js.Prop(flags[i].Key, flags[i].Value);
            }

            return Js.Obj(props);
        }

        [Fact]
        public void MarksRetrogradeCombustVargottamaExaltedAndDebilitated()
        {
            Assert.Equal("", NorthIndianChart.chartSymbols(Planet("Sa")).Str());
            Assert.Equal("*□↓", NorthIndianChart.chartSymbols(Planet("Sa",
                ("retro", Js.B(true)), ("vargottama", Js.B(true)), ("dignity", Js.S("debilitated")))).Str());
            Assert.Equal("^↑", NorthIndianChart.chartSymbols(Planet("Me",
                ("combust", Js.B(true)), ("dignity", Js.S("exalted")))).Str());
            Assert.Equal("", NorthIndianChart.chartSymbols(Planet("Ju", ("dignity", Js.S("own_sign")))).Str());

            Js planets = Js.Arr(Js.Obj(
                Js.Prop("label", Js.S("श")), Js.Prop("house", Js.N(9)), Js.Prop("retro", Js.B(true)),
                Js.Prop("vargottama", Js.B(true)), Js.Prop("dignity", Js.S("debilitated"))));
            string svg = NorthIndianChart.northIndianChartSvg(
                Js.Obj(Js.Prop("lagnaSignIndex", Js.N(4)), Js.Prop("planets", planets))).Str();
            Assert.Contains(">श<tspan font-size=\"125%\">*□↓</tspan></tspan>", svg, StringComparison.Ordinal);
        }

        [Fact]
        public void TheLegendLineIsEscapedAndEmptyWithoutText()
        {
            Assert.Equal("", KundliBrihadSections.chartLegend(Js.Undefined).Str());
            Assert.Equal("", KundliBrihadSections.chartLegend(Js.S("")).Str());
            Assert.Contains("* वक्री   ^ अस्त", KundliBrihadSections.chartLegend(Js.S("* वक्री   ^ अस्त")).Str(), StringComparison.Ordinal);
            Assert.Contains(">a &lt; b</div>", KundliBrihadSections.chartLegend(Js.S("a < b")).Str(), StringComparison.Ordinal);
        }

        [Fact]
        public void TheBrihadChartsCarryTheFlagsFromTheReportAndTheLegend()
        {
            const string report = "{\"Locale\":\"hi\",\"Ascendant\":{\"sign\":\"Aquarius\"},"
                + "\"Planets\":[{\"name\":\"Jupiter\",\"name_en\":\"Jupiter\",\"house_num\":5,\"retro\":true,"
                + "\"vargottama\":true,\"dignity\":\"own_sign\"},{\"name\":\"Mercury\",\"name_en\":\"Mercury\","
                + "\"house_num\":11,\"combust\":true,\"dignity\":\"exalted\"}],"
                + "\"DivisionalCharts\":[{\"varga\":\"D9\",\"lagna_sign\":\"Aquarius\",\"planets\":[{\"name\":\"Jupiter\","
                + "\"house\":5,\"retro\":true,\"vargottama\":true,\"dignity\":\"debilitated\"}]}]}";
            string html = PdfReports.RenderKundliBrihadHtml(report);
            Assert.Contains(">गु<tspan font-size=\"125%\">*□</tspan></tspan>", html, StringComparison.Ordinal);
            Assert.Contains(">बु<tspan font-size=\"125%\">^↑</tspan></tspan>", html, StringComparison.Ordinal);
            Assert.Contains(">गु<tspan font-size=\"125%\">*□↓</tspan></tspan>", html, StringComparison.Ordinal);
            const string legend = "<div class=\"chart-legend\" style=\"text-align:center;font-size:8.5pt;color:#5a5a5a;"
                + "margin:1mm 0 2mm;\">* वक्री   ^ अस्त   □ वर्गोत्तम   ↑ उच्च   ↓ नीच</div>";
            Assert.True(html.Split(legend).Length - 1 >= 2, "legend under the Lagna/Navamsa row and under the D9 block");
        }
    }
}
