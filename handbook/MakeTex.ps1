$ErrorActionPreference = 'Stop'

Push-Location $PSScriptRoot
try {
	pdflatex -interaction=nonstopmode -halt-on-error main.tex
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

	pdflatex -interaction=nonstopmode -halt-on-error main.tex
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

	Remove-Item -LiteralPath main.aux, main.log, main.toc, main.out -ErrorAction SilentlyContinue
}
finally {
	Pop-Location
}
