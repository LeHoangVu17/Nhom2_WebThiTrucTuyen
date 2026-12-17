<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:output method="html" encoding="utf-8"/>

	<xsl:template match="/">
		<html lang="vi">
			<head>
				<meta charset="utf-8"/>
				<meta name="viewport"
					  content="width=device-width, initial-scale=1"/>
				<title>Ngân hàng câu hỏi — ExamXML</title>
				<style>
					* { box-sizing: border-box; }
					body {
					margin: 0;
					font-family: "Segoe UI", Arial, sans-serif;
					color: #203247;
					background: #f4f7fb;
					}
					main {
					max-width: 1000px;
					margin: auto;
					padding: 40px 20px;
					}
					.label {
					color: #087f8c;
					font-size: 12px;
					font-weight: 700;
					letter-spacing: 2px;
					}
					h1 { font-size: 30px; margin-bottom: 10px; }
					.muted { color: #718096; }
					.toolbar {
					display: flex;
					justify-content: space-between;
					align-items: center;
					gap: 12px;
					margin-bottom: 25px;
					}
					a { color: #087f8c; }
					button {
					border: 0;
					border-radius: 8px;
					padding: 10px 18px;
					color: white;
					background: #087f8c;
					cursor: pointer;
					}
					article {
					background: white;
					padding: 24px;
					border: 1px solid #e5ebf1;
					border-radius: 14px;
					margin-bottom: 16px;
					break-inside: avoid;
					}
					.meta { color: #718096; font-size: 13px; }
					h2 {
					font-size: 17px;
					line-height: 1.6;
					white-space: pre-wrap;
					}
					.answers {
					display: grid;
					grid-template-columns: repeat(2, minmax(0, 1fr));
					gap: 10px;
					}
					.answer {
					border: 1px solid #e5ebf1;
					border-radius: 8px;
					padding: 12px;
					overflow-wrap: anywhere;
					}
					@media (max-width: 600px) {
					.answers { grid-template-columns: 1fr; }
					}
					@media print {
					body { background: white; }
					.toolbar { display: none; }
					main { padding: 0; }
					}
				</style>
			</head>

			<body>
				<main>
					<div class="label">EXAMXML · BẢN XEM XSLT</div>
					<h1>Ngân hàng câu hỏi</h1>
					<p class="muted">
						Tổng số:
						<strong>
							<xsl:value-of select="count(NganHangCauHoi/CauHoi)"/>
						</strong>
						câu hỏi
					</p>

					<div class="toolbar">
						<a href="/CauHoi">← Quay lại quản lý</a>
						<button type="button" onclick="window.print()">
							In danh sách
						</button>
					</div>

					<xsl:for-each select="NganHangCauHoi/CauHoi">
						<article>
							<div class="meta">
								<xsl:value-of select="@id"/>
								· <xsl:value-of select="@hocPhan"/>
								·
								<xsl:choose>
									<xsl:when test="@mucDo='De'">Dễ</xsl:when>
									<xsl:when test="@mucDo='Kho'">Khó</xsl:when>
									<xsl:otherwise>Trung bình</xsl:otherwise>
								</xsl:choose>
							</div>

							<h2>
								<xsl:value-of select="NoiDung"/>
							</h2>

							<div class="answers">
								<xsl:for-each select="DapAn">
									<div class="answer">
										<strong>
											<xsl:value-of select="@id"/>.
										</strong>
										<xsl:value-of select="."/>
									</div>
								</xsl:for-each>
							</div>
						</article>
					</xsl:for-each>

					<xsl:if test="count(NganHangCauHoi/CauHoi)=0">
						<p>Chưa có câu hỏi trong ngân hàng.</p>
					</xsl:if>
				</main>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>