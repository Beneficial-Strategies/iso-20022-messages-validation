# auth: Authorities

177 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `auth.001.001.01` | Information Request Opening | 203 | 0 | 1 | 10 |
| ✅ | `auth.001.001.02` **latest** | Information Request Opening | 297 | 1 | 2 | 15 |
| ✅ | `auth.002.001.01` | Information Request Response | 206 | 0 | 1 | 12 |
| ✅ | `auth.002.001.02` **latest** | Information Request Response | 300 | 1 | 2 | 17 |
| ✅ | `auth.003.001.01` **latest** | Information Request Status Change Notification | 7 | 0 | 1 | 0 |
| ✅ | `auth.008.001.02` **latest** | Regulatory Transaction Report | 193 | 4 | 2 | 3 |
| ✅ | `auth.009.001.02` **latest** | Regulatory Transaction Report Cancellation Request | 195 | 4 | 1 | 3 |
| ✅ | `auth.010.001.01` **latest** | Regulatory Transaction Report Status | 42 | 0 | 0 | 4 |
| ✅ | `auth.011.001.01` **latest** | Regulatory Transaction Report Cancellation Status | 42 | 0 | 0 | 4 |
| ✅ | `auth.012.001.01` | Money Market Secured Market Statistical Report | 79 | 1 | 2 | 5 |
| ✅ | `auth.012.001.02` **latest** | Money Market Secured Market Statistical Report | 78 | 0 | 2 | 5 |
| ✅ | `auth.013.001.01` | Money Market Unsecured Market Statistical Report | 68 | 1 | 2 | 6 |
| ✅ | `auth.013.001.02` **latest** | Money Market Unsecured Market Statistical Report | 67 | 0 | 2 | 6 |
| ✅ | `auth.014.001.01` | Money Market Foreign Exchange Swaps Statistical Report | 55 | 0 | 2 | 3 |
| ✅ | `auth.014.001.02` **latest** | Money Market Foreign Exchange Swaps Statistical Report | 57 | 0 | 2 | 3 |
| ✅ | `auth.015.001.01` | Money Market Overnight Index Swaps Statistical Report | 53 | 1 | 2 | 3 |
| ✅ | `auth.015.001.02` **latest** | Money Market Overnight Index Swaps Statistical Report | 52 | 0 | 2 | 3 |
| ✅ | `auth.016.001.01` | Financial Instrument Reporting Transaction Report | 326 | 0 | 3 | 26 |
| ✅ | `auth.016.001.02` | Financial Instrument Reporting Transaction Report | 326 | 0 | 3 | 26 |
| ✅ | `auth.016.001.03` **latest** | Financial Instrument Reporting Transaction Report | 362 | 0 | 3 | 28 |
| ✅ | `auth.017.001.01` | Financial Instrument Reporting Reference Data Report | 289 | 4 | 8 | 92 |
| ✅ | `auth.017.001.02` **latest** | Financial Instrument Reporting Reference Data Report | 290 | 4 | 8 | 92 |
| ✅ | `auth.018.001.01` | Contract Registration Request | 745 | 1 | 3 | 35 |
| ✅ | `auth.018.001.02` | Contract Registration Request | 941 | 1 | 3 | 47 |
| ✅ | `auth.018.001.03` | Contract Registration Request | 927 | 3 | 3 | 47 |
| ✅ | `auth.018.001.04` **latest** | Contract Registration Request | 983 | 3 | 3 | 47 |
| ✅ | `auth.019.001.01` | Contract Registration Confirmation | 848 | 1 | 2 | 38 |
| ✅ | `auth.019.001.02` | Contract Registration Confirmation | 1,096 | 1 | 2 | 54 |
| ✅ | `auth.019.001.03` | Contract Registration Confirmation | 1,081 | 3 | 2 | 54 |
| ✅ | `auth.019.001.04` **latest** | Contract Registration Confirmation | 1,145 | 3 | 2 | 54 |
| ✅ | `auth.020.001.01` | Contract Registration Closure Request | 214 | 0 | 2 | 9 |
| ✅ | `auth.020.001.02` | Contract Registration Closure Request | 302 | 0 | 2 | 15 |
| ✅ | `auth.020.001.03` | Contract Registration Closure Request | 393 | 0 | 2 | 20 |
| ✅ | `auth.020.001.04` **latest** | Contract Registration Closure Request | 416 | 0 | 2 | 20 |
| ✅ | `auth.021.001.01` | Contract Registration Amendment Request | 744 | 1 | 3 | 35 |
| ✅ | `auth.021.001.02` | Contract Registration Amendment Request | 940 | 1 | 3 | 47 |
| ✅ | `auth.021.001.03` | Contract Registration Amendment Request | 926 | 3 | 3 | 47 |
| ✅ | `auth.021.001.04` **latest** | Contract Registration Amendment Request | 982 | 3 | 3 | 47 |
| ✅ | `auth.022.001.01` | Contract Registration Statement | 1,237 | 2 | 5 | 51 |
| ✅ | `auth.022.001.02` | Contract Registration Statement | 1,579 | 2 | 5 | 74 |
| ✅ | `auth.022.001.03` | Contract Registration Statement | 1,581 | 5 | 6 | 76 |
| ✅ | `auth.022.001.04` **latest** | Contract Registration Statement | 1,663 | 5 | 6 | 76 |
| ✅ | `auth.023.001.01` | Contract Registration Statement Request | 219 | 0 | 2 | 8 |
| ✅ | `auth.023.001.02` | Contract Registration Statement Request | 307 | 0 | 2 | 14 |
| ✅ | `auth.023.001.03` | Contract Registration Statement Request | 307 | 0 | 2 | 14 |
| ✅ | `auth.023.001.04` **latest** | Contract Registration Statement Request | 325 | 0 | 2 | 14 |
| ✅ | `auth.024.001.01` | Payment Regulatory Information Notification | 311 | 1 | 2 | 10 |
| ✅ | `auth.024.001.02` | Payment Regulatory Information Notification | 431 | 1 | 2 | 19 |
| ✅ | `auth.024.001.03` | Payment Regulatory Information Notification | 430 | 2 | 3 | 19 |
| ✅ | `auth.024.001.04` **latest** | Payment Regulatory Information Notification | 454 | 2 | 3 | 19 |
| ✅ | `auth.025.001.01` | Currency Control Supporting Document Delivery | 283 | 0 | 2 | 8 |
| ✅ | `auth.025.001.02` | Currency Control Supporting Document Delivery | 397 | 0 | 2 | 16 |
| ✅ | `auth.025.001.03` | Currency Control Supporting Document Delivery | 406 | 0 | 2 | 17 |
| ✅ | `auth.025.001.04` **latest** | Currency Control Supporting Document Delivery | 430 | 0 | 2 | 17 |
| ✅ | `auth.026.001.01` | Currency Control Request Or Letter | 434 | 0 | 2 | 15 |
| ✅ | `auth.026.001.02` | Currency Control Request Or Letter | 636 | 0 | 2 | 29 |
| ✅ | `auth.026.001.03` | Currency Control Request Or Letter | 641 | 0 | 2 | 29 |
| ✅ | `auth.026.001.04` **latest** | Currency Control Request Or Letter | 689 | 0 | 2 | 29 |
| ✅ | `auth.027.001.01` | Currency Control Status Advice | 493 | 3 | 1 | 24 |
| ✅ | `auth.027.001.02` | Currency Control Status Advice | 679 | 3 | 1 | 36 |
| ✅ | `auth.027.001.03` | Currency Control Status Advice | 679 | 3 | 1 | 36 |
| ✅ | `auth.027.001.04` **latest** | Currency Control Status Advice | 723 | 3 | 1 | 36 |
| ✅ | `auth.028.001.01` **latest** | Money Market Statistical Report Status Advice | 36 | 0 | 2 | 4 |
| ✅ | `auth.029.001.01` | Derivatives Trade Report Query | 123 | 9 | 2 | 9 |
| ✅ | `auth.029.001.02` | Derivatives Trade Report Query | 124 | 12 | 2 | 8 |
| ✅ | `auth.029.001.03` | Derivatives Trade Report Query | 160 | 14 | 5 | 9 |
| ✅ | `auth.029.001.04` | Derivatives Trade Report Query | 292 | 7 | 5 | 17 |
| ✅ | `auth.029.001.05` **latest** | Derivatives Trade Report Query | 292 | 7 | 5 | 17 |
| ✅ | `auth.030.001.01` | Derivatives Trade Report | 5,514 | 136 | 18 | 372 |
| ✅ | `auth.030.001.02` | Derivatives Trade Report | 6,248 | 130 | 11 | 371 |
| ✅ | `auth.030.001.03` | Derivatives Trade Report | 11,811 | 253 | 68 | 1,068 |
| ✅ | `auth.030.001.04` **latest** | Derivatives Trade Report | 12,658 | 286 | 90 | 1,068 |
| ✅ | `auth.031.001.01` **latest** | Financial Instrument Reporting Status Advice | 38 | 0 | 3 | 5 |
| ✅ | `auth.032.001.01` **latest** | Financial Instrument Reporting Equity Transparency Data Report | 40 | 0 | 3 | 2 |
| ✅ | `auth.033.001.01` | Financial Instrument Reporting Non Equity Transparency Data Report | 132 | 0 | 3 | 14 |
| ✅ | `auth.033.001.02` | Financial Instrument Reporting Non Equity Transparency Data Report | 134 | 0 | 3 | 14 |
| ✅ | `auth.033.001.03` **latest** | Financial Instrument Reporting Non Equity Transparency Data Report | 134 | 0 | 3 | 14 |
| ✅ | `auth.034.001.01` **latest** | Invoice Tax Report | 338 | 0 | 2 | 13 |
| ✅ | `auth.035.001.01` **latest** | Financial Instrument Reporting Trading Volume Cap Data Report | 51 | 0 | 3 | 1 |
| ✅ | `auth.036.001.01` | Financial Instrument Reporting Reference Data Delta Report | 810 | 12 | 16 | 274 |
| ✅ | `auth.036.001.02` | Financial Instrument Reporting Reference Data Delta Report | 813 | 12 | 16 | 274 |
| ✅ | `auth.036.001.03` **latest** | Financial Instrument Reporting Reference Data Delta Report | 1,069 | 16 | 21 | 365 |
| ✅ | `auth.038.001.01` **latest** | Invoice Tax Report Status Advice | 57 | 0 | 2 | 4 |
| ✅ | `auth.039.001.01` **latest** | Financial Instrument Reporting Non Working Day Report | 41 | 0 | 1 | 2 |
| ✅ | `auth.040.001.01` **latest** | Financial Instrument Reporting Equity Trading Activity Report | 52 | 0 | 3 | 1 |
| ✅ | `auth.041.001.01` **latest** | Financial Instrument Reporting Non Equity Trading Activity Report | 44 | 0 | 3 | 1 |
| ✅ | `auth.042.001.01` | Financial Instrument Reporting Invalid Reference Data Report | 283 | 4 | 9 | 91 |
| ✅ | `auth.042.001.02` **latest** | Financial Instrument Reporting Invalid Reference Data Report | 284 | 4 | 9 | 91 |
| ✅ | `auth.043.001.01` **latest** | Financial Instrument Reporting Reference Data Index Report | 45 | 0 | 1 | 2 |
| ✅ | `auth.044.001.01` | Financial Instrument Reporting Equity Trading Activity Result | 58 | 0 | 4 | 1 |
| ✅ | `auth.044.001.02` | Financial Instrument Reporting Equity Trading Activity Result | 59 | 0 | 4 | 1 |
| ✅ | `auth.044.001.03` **latest** | Financial Instrument Reporting Equity Trading Activity Result | 70 | 0 | 4 | 1 |
| ✅ | `auth.045.001.01` | Financial Instrument Reporting Non Equity Trading Activity Result | 76 | 0 | 3 | 1 |
| ✅ | `auth.045.001.02` | Financial Instrument Reporting Non Equity Trading Activity Result | 77 | 0 | 3 | 1 |
| ✅ | `auth.045.001.03` **latest** | Financial Instrument Reporting Non Equity Trading Activity Result | 91 | 0 | 3 | 4 |
| ✅ | `auth.047.001.01` **latest** | Financial Instrument Reporting Country Code Report | 25 | 0 | 1 | 0 |
| ✅ | `auth.048.001.01` **latest** | Financial Instrument Reporting Currency Code Report | 31 | 0 | 1 | 0 |
| ✅ | `auth.049.001.01` | Financial Instrument Reporting Market Identification Code Report | 38 | 0 | 1 | 1 |
| ✅ | `auth.049.001.02` **latest** | Financial Instrument Reporting Market Identification Code Report | 38 | 0 | 1 | 1 |
| ✅ | `auth.050.001.01` **latest** | Financial Instrument Reporting Instrument Classification Report | 20 | 0 | 1 | 0 |
| ✅ | `auth.052.001.01` | Securities Financing Reporting Transaction Report | 5,263 | 0 | 9 | 1,842 |
| ✅ | `auth.052.001.02` **latest** | Securities Financing Reporting Transaction Report | 6,751 | 67 | 9 | 1,877 |
| ✅ | `auth.053.001.01` **latest** | Financial Instrument Reporting Trading Volume Cap Result Report | 53 | 0 | 1 | 1 |
| ✅ | `auth.054.001.01` **latest** | CCP Clearing Member Report | 69 | 0 | 1 | 2 |
| ✅ | `auth.055.001.01` **latest** | CCP Member Requirements Report | 78 | 0 | 1 | 1 |
| ✅ | `auth.056.001.01` **latest** | CCP Member Obligations Report | 46 | 0 | 1 | 0 |
| ✅ | `auth.057.001.01` | CCP Portfolio Stress Testing Definition Report | 59 | 0 | 1 | 2 |
| ✅ | `auth.057.001.02` **latest** | CCP Portfolio Stress Testing Definition Report | 58 | 0 | 1 | 2 |
| ✅ | `auth.058.001.01` **latest** | CCP Portfolio Stress Testing Result Report | 32 | 0 | 1 | 0 |
| ✅ | `auth.059.001.01` | CCP Income Statement And Capital Adequacy Report | 72 | 0 | 1 | 0 |
| ✅ | `auth.059.001.02` **latest** | CCP Income Statement And Capital Adequacy Report | 82 | 0 | 1 | 0 |
| ✅ | `auth.060.001.01` | CCP Daily Cash Flows Report | 60 | 0 | 1 | 0 |
| ✅ | `auth.060.001.02` **latest** | CCP Daily Cash Flows Report | 64 | 0 | 1 | 0 |
| ✅ | `auth.061.001.01` | CCP Investments Report | 49 | 0 | 1 | 1 |
| ✅ | `auth.061.001.02` **latest** | CCP Investments Report | 62 | 1 | 1 | 1 |
| ✅ | `auth.062.001.01` **latest** | CCP Liquidity Stress Testing Definition Report | 15 | 0 | 1 | 0 |
| ✅ | `auth.063.001.01` **latest** | CCP Liquidity Stress Testing Result Report | 241 | 0 | 2 | 1 |
| ✅ | `auth.064.001.01` | CCP Available Financial Resources Report | 30 | 0 | 1 | 2 |
| ✅ | `auth.064.001.02` **latest** | CCP Available Financial Resources Report | 34 | 2 | 1 | 2 |
| ✅ | `auth.065.001.01` **latest** | CCP Back Testing Definition Report | 17 | 0 | 1 | 1 |
| ✅ | `auth.066.001.01` **latest** | CCP Back Testing Result Report | 21 | 0 | 1 | 0 |
| ✅ | `auth.067.001.01` **latest** | CCP Collateral Report | 55 | 0 | 1 | 3 |
| ✅ | `auth.068.001.01` **latest** | CCP Account Position Report | 43 | 1 | 1 | 0 |
| ✅ | `auth.069.001.01` | CCP Cleared Product Report | 109 | 0 | 1 | 5 |
| ✅ | `auth.069.001.02` | CCP Cleared Product Report | 112 | 0 | 1 | 5 |
| ✅ | `auth.069.001.03` **latest** | CCP Cleared Product Report | 120 | 0 | 1 | 5 |
| ✅ | `auth.070.001.01` | Securities Financing Reporting Transaction Margin Data Report | 205 | 0 | 5 | 1 |
| ✅ | `auth.070.001.02` **latest** | Securities Financing Reporting Transaction Margin Data Report | 327 | 6 | 5 | 1 |
| ✅ | `auth.071.001.01` | Securities Financing Reporting Transaction Reused Collateral Data Report | 203 | 0 | 5 | 7 |
| ✅ | `auth.071.001.02` **latest** | Securities Financing Reporting Transaction Reused Collateral Data Report | 272 | 3 | 5 | 7 |
| ✅ | `auth.072.001.01` **latest** | Settlement Internaliser Report | 1,047 | 0 | 1 | 1 |
| ✅ | `auth.076.001.01` **latest** | Financial Supervised Party Identity Report | 143 | 1 | 3 | 2 |
| ✅ | `auth.077.001.01` **latest** | Financial Benchmark Report | 243 | 17 | 8 | 6 |
| ✅ | `auth.078.001.01` | Securities Financing Reporting Pairing Request | 42 | 0 | 1 | 1 |
| ✅ | `auth.078.001.02` **latest** | Securities Financing Reporting Pairing Request | 71 | 0 | 1 | 1 |
| ✅ | `auth.079.001.01` | Securities Financing Reporting Transaction State Report | 1,175 | 0 | 2 | 436 |
| ✅ | `auth.079.001.02` **latest** | Securities Financing Reporting Transaction State Report | 1,417 | 16 | 2 | 444 |
| ✅ | `auth.080.001.01` | Securities Financing Reporting Reconciliation Status Advice | 1,025 | 0 | 2 | 419 |
| ✅ | `auth.080.001.02` **latest** | Securities Financing Reporting Reconciliation Status Advice | 1,331 | 112 | 2 | 431 |
| ✅ | `auth.083.001.01` | Securities Financing Reporting Missing Collateral Request | 28 | 0 | 1 | 1 |
| ✅ | `auth.083.001.02` **latest** | Securities Financing Reporting Missing Collateral Request | 47 | 0 | 1 | 1 |
| ✅ | `auth.084.001.01` | Securities Financing Reporting Transaction Status Advice | 119 | 0 | 2 | 6 |
| ✅ | `auth.084.001.02` **latest** | Securities Financing Reporting Transaction Status Advice | 216 | 0 | 2 | 7 |
| ✅ | `auth.085.001.01` | Securities Financing Reporting Margin Data Transaction State Report | 68 | 0 | 2 | 2 |
| ✅ | `auth.085.001.02` **latest** | Securities Financing Reporting Margin Data Transaction State Report | 100 | 3 | 2 | 2 |
| ✅ | `auth.086.001.01` | Securities Financing Reporting Reused Collateral Data Transaction State Report | 71 | 0 | 2 | 4 |
| ✅ | `auth.086.001.02` **latest** | Securities Financing Reporting Reused Collateral Data Transaction State Report | 89 | 2 | 2 | 4 |
| ✅ | `auth.090.001.01` | Derivatives Trade Position Set Report | 518 | 2 | 1 | 23 |
| ✅ | `auth.090.001.02` **latest** | Derivatives Trade Position Set Report | 1,727 | 60 | 9 | 173 |
| ✅ | `auth.091.001.01` | Derivatives Trade Reconciliation Statistical Report | 180 | 0 | 1 | 4 |
| ✅ | `auth.091.001.02` | Derivatives Trade Reconciliation Statistical Report | 1,659 | 130 | 4 | 153 |
| ✅ | `auth.091.001.03` **latest** | Derivatives Trade Reconciliation Statistical Report | 1,642 | 128 | 4 | 153 |
| ✅ | `auth.092.001.01` | Derivatives Trade Rejection Statistical Report | 59 | 0 | 1 | 1 |
| ✅ | `auth.092.001.02` | Derivatives Trade Rejection Statistical Report | 81 | 0 | 1 | 1 |
| ✅ | `auth.092.001.03` | Derivatives Trade Rejection Statistical Report | 212 | 2 | 2 | 10 |
| ✅ | `auth.092.001.04` **latest** | Derivatives Trade Rejection Statistical Report | 181 | 2 | 2 | 10 |
| ✅ | `auth.094.001.01` | Securities Financing Reporting Transaction Query | 126 | 12 | 2 | 7 |
| ✅ | `auth.094.001.02` **latest** | Securities Financing Reporting Transaction Query | 129 | 17 | 1 | 6 |
| ✅ | `auth.100.001.01` **latest** | Settlement Fails Monthly Report | 23,001 | 8 | 3 | 1,241 |
| ✅ | `auth.101.001.01` **latest** | Settlement Fails Annual Report | 77 | 1 | 1 | 1 |
| ✅ | `auth.102.001.01` **latest** | Financial Instrument Reporting Cancellation Report | 284 | 4 | 8 | 92 |
| ✅ | `auth.105.001.01` **latest** | Securities Financing Reporting Position Set Report | 701 | 34 | 4 | 41 |
| ✅ | `auth.106.001.01` **latest** | Derivatives Trade Warnings Report | 455 | 12 | 4 | 22 |
| ✅ | `auth.107.001.01` | Derivatives Trade State Report | 1,101 | 24 | 8 | 98 |
| ✅ | `auth.107.001.02` **latest** | Derivatives Trade State Report | 1,178 | 27 | 10 | 98 |
| ✅ | `auth.108.001.01` | Derivatives Trade Margin Data Report | 1,090 | 16 | 10 | 57 |
| ✅ | `auth.108.001.02` **latest** | Derivatives Trade Margin Data Report | 1,094 | 16 | 14 | 57 |
| ✅ | `auth.109.001.01` | Derivatives Trade Margin Data Transaction State Report | 294 | 4 | 4 | 16 |
| ✅ | `auth.109.001.02` **latest** | Derivatives Trade Margin Data Transaction State Report | 295 | 4 | 5 | 16 |
| ✅ | `auth.112.001.01` **latest** | CCP Interoperability Report | 81 | 0 | 1 | 3 |
| ✅ | `auth.113.001.01` **latest** | Order Book Report | 297 | 6 | 1 | 11 |
| ✅ | `auth.114.001.01` **latest** | Regulatory Metadata Report | 201 | 2 | 2 | 3 |
| ✅ | `auth.120.001.01` **latest** | Financial Instrument Status Report | 57 | 0 | 1 | 3 |
| ✅ | `auth.121.001.01` **latest** | Trading System Status Report | 51 | 0 | 1 | 3 |
| ✅ | `auth.122.001.01` **latest** | Pre Trade Input Market Data Report | 83 | 0 | 4 | 3 |
| ✅ | `auth.123.001.01` **latest** | Pre Trade Output Market Data Report | 83 | 0 | 1 | 1 |
| ✅ | `auth.124.001.01` **latest** | Post Trade Market Data Report | 103 | 0 | 1 | 4 |

[All areas](../MessageCoverage.md)
