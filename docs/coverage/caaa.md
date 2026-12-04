# caaa: Acceptor to Acquirer Card Transactions

295 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caaa.001.001.01` | Acceptor Authorisation Request | 313 | 0 | 0 | 34 |
| ✅ | `caaa.001.001.02` | Acceptor Authorisation Request | 348 | 0 | 0 | 40 |
| ✅ | `caaa.001.001.03` | Acceptor Authorisation Request | 1,291 | 0 | 0 | 102 |
| ✅ | `caaa.001.001.04` | Acceptor Authorisation Request | 1,427 | 0 | 1 | 109 |
| ✅ | `caaa.001.001.05` | Acceptor Authorisation Request | 1,568 | 0 | 1 | 108 |
| ✅ | `caaa.001.001.06` | Acceptor Authorisation Request | 1,586 | 0 | 1 | 108 |
| ✅ | `caaa.001.001.07` | Acceptor Authorisation Request | 1,900 | 0 | 1 | 128 |
| ✅ | `caaa.001.001.08` | Acceptor Authorisation Request | 1,251 | 0 | 1 | 92 |
| ✅ | `caaa.001.001.09` | Acceptor Authorisation Request | 1,856 | 0 | 1 | 162 |
| ✅ | `caaa.001.001.10` | Acceptor Authorisation Request | 1,892 | 0 | 1 | 157 |
| ✅ | `caaa.001.001.11` | Acceptor Authorisation Request | 1,900 | 0 | 1 | 159 |
| ✅ | `caaa.001.001.12` | Acceptor Authorisation Request | 1,946 | 0 | 1 | 174 |
| ✅ | `caaa.001.001.13` | Acceptor Authorisation Request | 2,254 | 0 | 1 | 212 |
| ✅ | `caaa.001.001.14` | Acceptor Authorisation Request | 3,317 | 4 | 8 | 341 |
| ✅ | `caaa.001.001.15` **latest** | Acceptor Authorisation Request | 3,438 | 4 | 8 | 358 |
| ✅ | `caaa.002.001.01` | Acceptor Authorisation Response | 265 | 0 | 0 | 34 |
| ✅ | `caaa.002.001.02` | Acceptor Authorisation Response | 184 | 0 | 0 | 22 |
| ✅ | `caaa.002.001.03` | Acceptor Authorisation Response | 234 | 0 | 0 | 22 |
| ✅ | `caaa.002.001.04` | Acceptor Authorisation Response | 337 | 0 | 1 | 30 |
| ✅ | `caaa.002.001.05` | Acceptor Authorisation Response | 368 | 0 | 1 | 30 |
| ✅ | `caaa.002.001.06` | Acceptor Authorisation Response | 371 | 0 | 1 | 30 |
| ✅ | `caaa.002.001.07` | Acceptor Authorisation Response | 390 | 0 | 1 | 30 |
| ✅ | `caaa.002.001.08` | Acceptor Authorisation Response | 631 | 0 | 1 | 52 |
| ✅ | `caaa.002.001.09` | Acceptor Authorisation Response | 1,986 | 0 | 1 | 205 |
| ✅ | `caaa.002.001.10` | Acceptor Authorisation Response | 2,020 | 0 | 1 | 198 |
| ✅ | `caaa.002.001.11` | Acceptor Authorisation Response | 2,020 | 0 | 1 | 200 |
| ✅ | `caaa.002.001.12` | Acceptor Authorisation Response | 2,067 | 0 | 1 | 214 |
| ✅ | `caaa.002.001.13` | Acceptor Authorisation Response | 2,380 | 0 | 1 | 251 |
| ✅ | `caaa.002.001.14` | Acceptor Authorisation Response | 2,381 | 0 | 2 | 251 |
| ✅ | `caaa.002.001.15` **latest** | Acceptor Authorisation Response | 2,502 | 0 | 2 | 268 |
| ✅ | `caaa.003.001.01` | Acceptor Completion Advice | 280 | 0 | 0 | 27 |
| ✅ | `caaa.003.001.02` | Acceptor Completion Advice | 313 | 0 | 0 | 34 |
| ✅ | `caaa.003.001.03` | Acceptor Completion Advice | 1,222 | 0 | 0 | 96 |
| ✅ | `caaa.003.001.04` | Acceptor Completion Advice | 1,297 | 0 | 1 | 95 |
| ✅ | `caaa.003.001.05` | Acceptor Completion Advice | 1,433 | 0 | 1 | 94 |
| ✅ | `caaa.003.001.06` | Acceptor Completion Advice | 1,448 | 0 | 1 | 94 |
| ✅ | `caaa.003.001.07` | Acceptor Completion Advice | 1,921 | 0 | 1 | 131 |
| ✅ | `caaa.003.001.08` | Acceptor Completion Advice | 1,271 | 0 | 1 | 95 |
| ✅ | `caaa.003.001.09` | Acceptor Completion Advice | 1,875 | 0 | 1 | 165 |
| ✅ | `caaa.003.001.10` | Acceptor Completion Advice | 1,911 | 0 | 1 | 160 |
| ✅ | `caaa.003.001.11` | Acceptor Completion Advice | 1,919 | 0 | 1 | 162 |
| ✅ | `caaa.003.001.12` | Acceptor Completion Advice | 1,965 | 0 | 1 | 177 |
| ✅ | `caaa.003.001.13` | Acceptor Completion Advice | 2,269 | 0 | 1 | 214 |
| ✅ | `caaa.003.001.14` | Acceptor Completion Advice | 3,332 | 4 | 8 | 343 |
| ✅ | `caaa.003.001.15` **latest** | Acceptor Completion Advice | 3,453 | 4 | 8 | 360 |
| ✅ | `caaa.004.001.01` | Acceptor Completion Advice Response | 230 | 0 | 0 | 30 |
| ✅ | `caaa.004.001.02` | Acceptor Completion Advice Response | 150 | 0 | 0 | 18 |
| ✅ | `caaa.004.001.03` | Acceptor Completion Advice Response | 159 | 0 | 0 | 18 |
| ✅ | `caaa.004.001.04` | Acceptor Completion Advice Response | 195 | 0 | 1 | 18 |
| ✅ | `caaa.004.001.05` | Acceptor Completion Advice Response | 210 | 0 | 1 | 19 |
| ✅ | `caaa.004.001.06` | Acceptor Completion Advice Response | 211 | 0 | 1 | 19 |
| ✅ | `caaa.004.001.07` | Acceptor Completion Advice Response | 232 | 0 | 1 | 19 |
| ✅ | `caaa.004.001.08` | Acceptor Completion Advice Response | 1,276 | 0 | 1 | 122 |
| ✅ | `caaa.004.001.09` | Acceptor Completion Advice Response | 1,314 | 0 | 1 | 119 |
| ✅ | `caaa.004.001.10` | Acceptor Completion Advice Response | 1,303 | 0 | 1 | 119 |
| ✅ | `caaa.004.001.11` | Acceptor Completion Advice Response | 1,270 | 0 | 1 | 120 |
| ✅ | `caaa.004.001.12` | Acceptor Completion Advice Response | 1,457 | 0 | 1 | 142 |
| ✅ | `caaa.004.001.13` | Acceptor Completion Advice Response | 1,458 | 0 | 2 | 142 |
| ✅ | `caaa.004.001.14` **latest** | Acceptor Completion Advice Response | 1,461 | 0 | 2 | 142 |
| ✅ | `caaa.005.001.01` | Acceptor Cancellation Request | 229 | 0 | 0 | 20 |
| ✅ | `caaa.005.001.02` | Acceptor Cancellation Request | 261 | 0 | 0 | 26 |
| ✅ | `caaa.005.001.03` | Acceptor Cancellation Request | 274 | 0 | 0 | 25 |
| ✅ | `caaa.005.001.04` | Acceptor Cancellation Request | 321 | 0 | 0 | 25 |
| ✅ | `caaa.005.001.05` | Acceptor Cancellation Request | 367 | 0 | 0 | 25 |
| ✅ | `caaa.005.001.06` | Acceptor Cancellation Request | 380 | 0 | 0 | 25 |
| ✅ | `caaa.005.001.07` | Acceptor Cancellation Request | 896 | 0 | 0 | 70 |
| ✅ | `caaa.005.001.08` | Acceptor Cancellation Request | 902 | 0 | 0 | 70 |
| ✅ | `caaa.005.001.09` | Acceptor Cancellation Request | 1,403 | 0 | 0 | 123 |
| ✅ | `caaa.005.001.10` | Acceptor Cancellation Request | 1,441 | 0 | 0 | 120 |
| ✅ | `caaa.005.001.11` | Acceptor Cancellation Request | 1,432 | 0 | 0 | 120 |
| ✅ | `caaa.005.001.12` | Acceptor Cancellation Request | 1,399 | 0 | 0 | 121 |
| ✅ | `caaa.005.001.13` | Acceptor Cancellation Request | 1,586 | 0 | 0 | 143 |
| ✅ | `caaa.005.001.14` | Acceptor Cancellation Request | 2,649 | 4 | 7 | 272 |
| ✅ | `caaa.005.001.15` **latest** | Acceptor Cancellation Request | 2,652 | 4 | 7 | 272 |
| ✅ | `caaa.006.001.01` | Acceptor Cancellation Response | 252 | 0 | 0 | 33 |
| ✅ | `caaa.006.001.02` | Acceptor Cancellation Response | 171 | 0 | 0 | 21 |
| ✅ | `caaa.006.001.03` | Acceptor Cancellation Response | 179 | 0 | 0 | 21 |
| ✅ | `caaa.006.001.04` | Acceptor Cancellation Response | 214 | 0 | 0 | 21 |
| ✅ | `caaa.006.001.05` | Acceptor Cancellation Response | 230 | 0 | 0 | 22 |
| ✅ | `caaa.006.001.06` | Acceptor Cancellation Response | 231 | 0 | 0 | 22 |
| ✅ | `caaa.006.001.07` | Acceptor Cancellation Response | 252 | 0 | 0 | 22 |
| ✅ | `caaa.006.001.08` | Acceptor Cancellation Response | 1,399 | 0 | 0 | 141 |
| ✅ | `caaa.006.001.09` | Acceptor Cancellation Response | 1,436 | 0 | 0 | 137 |
| ✅ | `caaa.006.001.10` | Acceptor Cancellation Response | 1,424 | 0 | 0 | 137 |
| ✅ | `caaa.006.001.11` | Acceptor Cancellation Response | 1,401 | 0 | 0 | 138 |
| ✅ | `caaa.006.001.12` | Acceptor Cancellation Response | 1,591 | 0 | 0 | 160 |
| ✅ | `caaa.006.001.13` | Acceptor Cancellation Response | 1,592 | 0 | 1 | 160 |
| ✅ | `caaa.006.001.14` **latest** | Acceptor Cancellation Response | 1,595 | 0 | 1 | 160 |
| ✅ | `caaa.007.001.01` | Acceptor Cancellation Advice | 248 | 0 | 0 | 25 |
| ✅ | `caaa.007.001.02` | Acceptor Cancellation Advice | 271 | 0 | 0 | 28 |
| ✅ | `caaa.007.001.03` | Acceptor Cancellation Advice | 284 | 0 | 0 | 27 |
| ✅ | `caaa.007.001.04` | Acceptor Cancellation Advice | 332 | 0 | 0 | 27 |
| ✅ | `caaa.007.001.05` | Acceptor Cancellation Advice | 379 | 0 | 0 | 27 |
| ✅ | `caaa.007.001.06` | Acceptor Cancellation Advice | 395 | 0 | 0 | 28 |
| ✅ | `caaa.007.001.07` | Acceptor Cancellation Advice | 912 | 0 | 0 | 73 |
| ✅ | `caaa.007.001.08` | Acceptor Cancellation Advice | 918 | 0 | 0 | 73 |
| ✅ | `caaa.007.001.09` | Acceptor Cancellation Advice | 1,418 | 0 | 0 | 126 |
| ✅ | `caaa.007.001.10` | Acceptor Cancellation Advice | 1,456 | 0 | 0 | 123 |
| ✅ | `caaa.007.001.11` | Acceptor Cancellation Advice | 1,447 | 0 | 0 | 123 |
| ✅ | `caaa.007.001.12` | Acceptor Cancellation Advice | 1,414 | 0 | 0 | 124 |
| ✅ | `caaa.007.001.13` | Acceptor Cancellation Advice | 1,601 | 0 | 0 | 146 |
| ✅ | `caaa.007.001.14` | Acceptor Cancellation Advice | 2,664 | 4 | 7 | 275 |
| ✅ | `caaa.007.001.15` **latest** | Acceptor Cancellation Advice | 2,785 | 4 | 7 | 292 |
| ✅ | `caaa.008.001.01` | Acceptor Cancellation Advice Response | 229 | 0 | 0 | 29 |
| ✅ | `caaa.008.001.02` | Acceptor Cancellation Advice Response | 150 | 0 | 0 | 18 |
| ✅ | `caaa.008.001.03` | Acceptor Cancellation Advice Response | 159 | 0 | 0 | 18 |
| ✅ | `caaa.008.001.04` | Acceptor Cancellation Advice Response | 192 | 0 | 0 | 18 |
| ✅ | `caaa.008.001.05` | Acceptor Cancellation Advice Response | 207 | 0 | 0 | 19 |
| ✅ | `caaa.008.001.06` | Acceptor Cancellation Advice Response | 208 | 0 | 0 | 19 |
| ✅ | `caaa.008.001.07` | Acceptor Cancellation Advice Response | 229 | 0 | 0 | 19 |
| ✅ | `caaa.008.001.08` | Acceptor Cancellation Advice Response | 1,273 | 0 | 0 | 122 |
| ✅ | `caaa.008.001.09` | Acceptor Cancellation Advice Response | 1,311 | 0 | 0 | 119 |
| ✅ | `caaa.008.001.10` | Acceptor Cancellation Advice Response | 1,300 | 0 | 0 | 119 |
| ✅ | `caaa.008.001.11` | Acceptor Cancellation Advice Response | 1,267 | 0 | 0 | 120 |
| ✅ | `caaa.008.001.12` | Acceptor Cancellation Advice Response | 1,454 | 0 | 0 | 142 |
| ✅ | `caaa.008.001.13` | Acceptor Cancellation Advice Response | 1,455 | 0 | 1 | 142 |
| ✅ | `caaa.008.001.14` **latest** | Acceptor Cancellation Advice Response | 1,458 | 0 | 1 | 142 |
| ✅ | `caaa.009.001.01` | Acceptor Reconciliation Request | 109 | 0 | 0 | 9 |
| ✅ | `caaa.009.001.02` | Acceptor Reconciliation Request | 110 | 0 | 0 | 10 |
| ✅ | `caaa.009.001.03` | Acceptor Reconciliation Request | 150 | 0 | 0 | 14 |
| ✅ | `caaa.009.001.04` | Acceptor Reconciliation Request | 168 | 0 | 0 | 14 |
| ✅ | `caaa.009.001.05` | Acceptor Reconciliation Request | 181 | 0 | 0 | 15 |
| ✅ | `caaa.009.001.06` | Acceptor Reconciliation Request | 190 | 0 | 0 | 15 |
| ✅ | `caaa.009.001.07` | Acceptor Reconciliation Request | 776 | 0 | 0 | 68 |
| ✅ | `caaa.009.001.08` | Acceptor Reconciliation Request | 1,277 | 0 | 0 | 121 |
| ✅ | `caaa.009.001.09` | Acceptor Reconciliation Request | 1,316 | 0 | 0 | 118 |
| ✅ | `caaa.009.001.10` | Acceptor Reconciliation Request | 1,305 | 0 | 0 | 118 |
| ✅ | `caaa.009.001.11` | Acceptor Reconciliation Request | 1,272 | 0 | 0 | 119 |
| ✅ | `caaa.009.001.12` | Acceptor Reconciliation Request | 1,459 | 0 | 0 | 141 |
| ✅ | `caaa.009.001.13` | Acceptor Reconciliation Request | 1,460 | 0 | 1 | 141 |
| ✅ | `caaa.009.001.14` **latest** | Acceptor Reconciliation Request | 1,463 | 0 | 1 | 141 |
| ✅ | `caaa.010.001.01` | Acceptor Reconciliation Response | 112 | 0 | 0 | 10 |
| ✅ | `caaa.010.001.02` | Acceptor Reconciliation Response | 111 | 0 | 0 | 11 |
| ✅ | `caaa.010.001.03` | Acceptor Reconciliation Response | 115 | 0 | 0 | 11 |
| ✅ | `caaa.010.001.04` | Acceptor Reconciliation Response | 131 | 0 | 0 | 11 |
| ✅ | `caaa.010.001.05` | Acceptor Reconciliation Response | 144 | 0 | 0 | 12 |
| ✅ | `caaa.010.001.06` | Acceptor Reconciliation Response | 236 | 0 | 0 | 19 |
| ✅ | `caaa.010.001.07` | Acceptor Reconciliation Response | 1,281 | 0 | 0 | 122 |
| ✅ | `caaa.010.001.08` | Acceptor Reconciliation Response | 1,320 | 0 | 0 | 119 |
| ✅ | `caaa.010.001.09` | Acceptor Reconciliation Response | 1,309 | 0 | 0 | 119 |
| ✅ | `caaa.010.001.10` | Acceptor Reconciliation Response | 1,276 | 0 | 0 | 120 |
| ✅ | `caaa.010.001.11` | Acceptor Reconciliation Response | 1,463 | 0 | 0 | 142 |
| ✅ | `caaa.010.001.12` | Acceptor Reconciliation Response | 1,464 | 0 | 1 | 142 |
| ✅ | `caaa.010.001.13` **latest** | Acceptor Reconciliation Response | 1,467 | 0 | 1 | 142 |
| ✅ | `caaa.011.001.01` | Acceptor Batch Transfer | 459 | 0 | 0 | 47 |
| ✅ | `caaa.011.001.02` | Acceptor Batch Transfer | 1,102 | 0 | 0 | 116 |
| ✅ | `caaa.011.001.03` | Acceptor Batch Transfer | 3,020 | 0 | 0 | 241 |
| ✅ | `caaa.011.001.04` | Acceptor Batch Transfer | 3,433 | 0 | 0 | 263 |
| ✅ | `caaa.011.001.05` | Acceptor Batch Transfer | 3,858 | 0 | 0 | 258 |
| ✅ | `caaa.011.001.06` | Acceptor Batch Transfer | 3,917 | 0 | 0 | 258 |
| ✅ | `caaa.011.001.07` | Acceptor Batch Transfer | 5,175 | 0 | 0 | 364 |
| ✅ | `caaa.011.001.08` | Acceptor Batch Transfer | 4,187 | 0 | 0 | 314 |
| ✅ | `caaa.011.001.09` | Acceptor Batch Transfer | 8,113 | 0 | 0 | 744 |
| ✅ | `caaa.011.001.10` | Acceptor Batch Transfer | 10,625 | 0 | 0 | 935 |
| ✅ | `caaa.011.001.11` | Acceptor Batch Transfer | 10,606 | 0 | 0 | 941 |
| ✅ | `caaa.011.001.12` | Acceptor Batch Transfer | 10,637 | 0 | 0 | 989 |
| ✅ | `caaa.011.001.13` | Acceptor Batch Transfer | 12,298 | 0 | 0 | 1,189 |
| ✅ | `caaa.011.001.14` | Acceptor Batch Transfer | 16,553 | 16 | 31 | 1,705 |
| ✅ | `caaa.011.001.15` **latest** | Acceptor Batch Transfer | 17,046 | 16 | 31 | 1,773 |
| ✅ | `caaa.012.001.01` | Acceptor Batch Transfer Response | 331 | 0 | 0 | 45 |
| ✅ | `caaa.012.001.02` | Acceptor Batch Transfer Response | 257 | 0 | 0 | 35 |
| ✅ | `caaa.012.001.03` | Acceptor Batch Transfer Response | 260 | 0 | 0 | 33 |
| ✅ | `caaa.012.001.04` | Acceptor Batch Transfer Response | 317 | 0 | 0 | 35 |
| ✅ | `caaa.012.001.05` | Acceptor Batch Transfer Response | 328 | 0 | 0 | 36 |
| ✅ | `caaa.012.001.06` | Acceptor Batch Transfer Response | 329 | 0 | 0 | 36 |
| ✅ | `caaa.012.001.07` | Acceptor Batch Transfer Response | 251 | 0 | 0 | 21 |
| ✅ | `caaa.012.001.08` | Acceptor Batch Transfer Response | 4,690 | 0 | 0 | 460 |
| ✅ | `caaa.012.001.09` | Acceptor Batch Transfer Response | 4,844 | 0 | 0 | 448 |
| ✅ | `caaa.012.001.10` | Acceptor Batch Transfer Response | 4,803 | 0 | 0 | 448 |
| ✅ | `caaa.012.001.11` | Acceptor Batch Transfer Response | 4,683 | 0 | 0 | 452 |
| ✅ | `caaa.012.001.12` | Acceptor Batch Transfer Response | 5,422 | 0 | 0 | 540 |
| ✅ | `caaa.012.001.13` | Acceptor Batch Transfer Response | 5,426 | 0 | 4 | 540 |
| ✅ | `caaa.012.001.14` **latest** | Acceptor Batch Transfer Response | 5,438 | 0 | 4 | 540 |
| ✅ | `caaa.013.001.01` | Acceptor Diagnostic Request | 85 | 0 | 0 | 8 |
| ✅ | `caaa.013.001.02` | Acceptor Diagnostic Request | 87 | 0 | 0 | 9 |
| ✅ | `caaa.013.001.03` | Acceptor Diagnostic Request | 133 | 0 | 0 | 13 |
| ✅ | `caaa.013.001.04` | Acceptor Diagnostic Request | 150 | 0 | 0 | 13 |
| ✅ | `caaa.013.001.05` | Acceptor Diagnostic Request | 163 | 0 | 0 | 14 |
| ✅ | `caaa.013.001.06` | Acceptor Diagnostic Request | 172 | 0 | 0 | 14 |
| ✅ | `caaa.013.001.07` | Acceptor Diagnostic Request | 334 | 0 | 0 | 36 |
| ✅ | `caaa.013.001.08` | Acceptor Diagnostic Request | 1,260 | 0 | 0 | 120 |
| ✅ | `caaa.013.001.09` | Acceptor Diagnostic Request | 1,298 | 0 | 0 | 117 |
| ✅ | `caaa.013.001.10` | Acceptor Diagnostic Request | 1,287 | 0 | 0 | 117 |
| ✅ | `caaa.013.001.11` | Acceptor Diagnostic Request | 1,254 | 0 | 0 | 118 |
| ✅ | `caaa.013.001.12` | Acceptor Diagnostic Request | 1,441 | 0 | 0 | 140 |
| ✅ | `caaa.013.001.13` | Acceptor Diagnostic Request | 1,442 | 0 | 1 | 140 |
| ✅ | `caaa.013.001.14` **latest** | Acceptor Diagnostic Request | 1,445 | 0 | 1 | 140 |
| ✅ | `caaa.014.001.01` | Acceptor Diagnostic Response | 88 | 0 | 0 | 9 |
| ✅ | `caaa.014.001.02` | Acceptor Diagnostic Response | 90 | 0 | 0 | 10 |
| ✅ | `caaa.014.001.03` | Acceptor Diagnostic Response | 100 | 0 | 0 | 10 |
| ✅ | `caaa.014.001.04` | Acceptor Diagnostic Response | 117 | 0 | 0 | 10 |
| ✅ | `caaa.014.001.05` | Acceptor Diagnostic Response | 129 | 0 | 0 | 11 |
| ✅ | `caaa.014.001.06` | Acceptor Diagnostic Response | 337 | 0 | 0 | 37 |
| ✅ | `caaa.014.001.07` | Acceptor Diagnostic Response | 1,263 | 0 | 0 | 121 |
| ✅ | `caaa.014.001.08` | Acceptor Diagnostic Response | 1,301 | 0 | 0 | 118 |
| ✅ | `caaa.014.001.09` | Acceptor Diagnostic Response | 1,290 | 0 | 0 | 118 |
| ✅ | `caaa.014.001.10` | Acceptor Diagnostic Response | 1,257 | 0 | 0 | 119 |
| ✅ | `caaa.014.001.11` | Acceptor Diagnostic Response | 1,444 | 0 | 0 | 141 |
| ✅ | `caaa.014.001.12` | Acceptor Diagnostic Response | 1,445 | 0 | 1 | 141 |
| ✅ | `caaa.014.001.13` **latest** | Acceptor Diagnostic Response | 1,448 | 0 | 1 | 141 |
| ✅ | `caaa.015.001.01` | Acceptor Rejection | 33 | 0 | 0 | 3 |
| ✅ | `caaa.015.001.02` | Acceptor Rejection | 31 | 0 | 0 | 3 |
| ✅ | `caaa.015.001.03` | Acceptor Rejection | 31 | 0 | 0 | 3 |
| ✅ | `caaa.015.001.04` | Acceptor Rejection | 34 | 0 | 0 | 3 |
| ✅ | `caaa.015.001.05` | Acceptor Rejection | 46 | 0 | 0 | 4 |
| ✅ | `caaa.015.001.06` **latest** | Acceptor Rejection | 76 | 0 | 0 | 4 |
| ✅ | `caaa.016.001.01` | Acceptor Currency Conversion Request | 286 | 0 | 0 | 24 |
| ✅ | `caaa.016.001.02` | Acceptor Currency Conversion Request | 325 | 0 | 0 | 23 |
| ✅ | `caaa.016.001.03` | Acceptor Currency Conversion Request | 345 | 0 | 0 | 23 |
| ✅ | `caaa.016.001.04` | Acceptor Currency Conversion Request | 356 | 0 | 0 | 23 |
| ✅ | `caaa.016.001.05` | Acceptor Currency Conversion Request | 843 | 0 | 0 | 69 |
| ✅ | `caaa.016.001.06` | Acceptor Currency Conversion Request | 1,122 | 0 | 0 | 91 |
| ✅ | `caaa.016.001.07` | Acceptor Currency Conversion Request | 1,832 | 0 | 0 | 178 |
| ✅ | `caaa.016.001.08` | Acceptor Currency Conversion Request | 1,867 | 0 | 0 | 172 |
| ✅ | `caaa.016.001.09` | Acceptor Currency Conversion Request | 1,882 | 0 | 0 | 176 |
| ✅ | `caaa.016.001.10` | Acceptor Currency Conversion Request | 1,922 | 0 | 0 | 190 |
| ✅ | `caaa.016.001.11` | Acceptor Currency Conversion Request | 2,233 | 0 | 0 | 228 |
| ✅ | `caaa.016.001.12` | Acceptor Currency Conversion Request | 2,248 | 0 | 1 | 231 |
| ✅ | `caaa.016.001.13` **latest** | Acceptor Currency Conversion Request | 2,369 | 0 | 1 | 248 |
| ✅ | `caaa.017.001.01` | Acceptor Currency Conversion Response | 209 | 0 | 0 | 18 |
| ✅ | `caaa.017.001.02` | Acceptor Currency Conversion Response | 248 | 0 | 0 | 17 |
| ✅ | `caaa.017.001.03` | Acceptor Currency Conversion Response | 268 | 0 | 0 | 18 |
| ✅ | `caaa.017.001.04` | Acceptor Currency Conversion Response | 271 | 0 | 0 | 18 |
| ✅ | `caaa.017.001.05` | Acceptor Currency Conversion Response | 289 | 0 | 0 | 18 |
| ✅ | `caaa.017.001.06` | Acceptor Currency Conversion Response | 530 | 0 | 0 | 40 |
| ✅ | `caaa.017.001.07` | Acceptor Currency Conversion Response | 1,783 | 0 | 0 | 177 |
| ✅ | `caaa.017.001.08` | Acceptor Currency Conversion Response | 1,818 | 0 | 0 | 171 |
| ✅ | `caaa.017.001.09` | Acceptor Currency Conversion Response | 1,821 | 0 | 0 | 173 |
| ✅ | `caaa.017.001.10` | Acceptor Currency Conversion Response | 1,862 | 0 | 0 | 187 |
| ✅ | `caaa.017.001.11` | Acceptor Currency Conversion Response | 2,173 | 0 | 0 | 225 |
| ✅ | `caaa.017.001.12` | Acceptor Currency Conversion Response | 2,174 | 0 | 1 | 225 |
| ✅ | `caaa.017.001.13` **latest** | Acceptor Currency Conversion Response | 2,295 | 0 | 1 | 242 |
| ✅ | `caaa.018.001.01` | Acceptor Currency Conversion Advice | 270 | 0 | 0 | 17 |
| ✅ | `caaa.018.001.02` | Acceptor Currency Conversion Advice | 288 | 0 | 0 | 17 |
| ✅ | `caaa.018.001.03` | Acceptor Currency Conversion Advice | 529 | 0 | 0 | 39 |
| ✅ | `caaa.018.001.04` | Acceptor Currency Conversion Advice | 1,781 | 0 | 0 | 176 |
| ✅ | `caaa.018.001.05` | Acceptor Currency Conversion Advice | 1,816 | 0 | 0 | 170 |
| ✅ | `caaa.018.001.06` | Acceptor Currency Conversion Advice | 1,819 | 0 | 0 | 172 |
| ✅ | `caaa.018.001.07` | Acceptor Currency Conversion Advice | 1,860 | 0 | 0 | 186 |
| ✅ | `caaa.018.001.08` | Acceptor Currency Conversion Advice | 2,171 | 0 | 0 | 224 |
| ✅ | `caaa.018.001.09` | Acceptor Currency Conversion Advice | 2,172 | 0 | 1 | 224 |
| ✅ | `caaa.018.001.10` **latest** | Acceptor Currency Conversion Advice | 2,293 | 0 | 1 | 241 |
| ✅ | `caaa.019.001.01` | Acceptor Currency Conversion Advice Response | 208 | 0 | 0 | 19 |
| ✅ | `caaa.019.001.02` | Acceptor Currency Conversion Advice Response | 229 | 0 | 0 | 19 |
| ✅ | `caaa.019.001.03` | Acceptor Currency Conversion Advice Response | 1,273 | 0 | 0 | 122 |
| ✅ | `caaa.019.001.04` | Acceptor Currency Conversion Advice Response | 1,311 | 0 | 0 | 119 |
| ✅ | `caaa.019.001.05` | Acceptor Currency Conversion Advice Response | 1,300 | 0 | 0 | 119 |
| ✅ | `caaa.019.001.06` | Acceptor Currency Conversion Advice Response | 1,267 | 0 | 0 | 120 |
| ✅ | `caaa.019.001.07` | Acceptor Currency Conversion Advice Response | 1,454 | 0 | 0 | 142 |
| ✅ | `caaa.019.001.08` | Acceptor Currency Conversion Advice Response | 1,455 | 0 | 1 | 142 |
| ✅ | `caaa.019.001.09` **latest** | Acceptor Currency Conversion Advice Response | 1,458 | 0 | 1 | 142 |
| ✅ | `caaa.020.001.01` | Transaction Advice | 1,875 | 0 | 1 | 165 |
| ✅ | `caaa.020.001.02` | Transaction Advice | 1,911 | 0 | 1 | 160 |
| ✅ | `caaa.020.001.03` | Transaction Advice | 1,919 | 0 | 1 | 162 |
| ✅ | `caaa.020.001.04` | Transaction Advice | 1,965 | 0 | 1 | 177 |
| ✅ | `caaa.020.001.05` | Transaction Advice | 2,269 | 0 | 1 | 214 |
| ✅ | `caaa.020.001.06` | Transaction Advice | 3,332 | 4 | 8 | 343 |
| ✅ | `caaa.020.001.07` **latest** | Transaction Advice | 3,453 | 4 | 8 | 360 |
| ✅ | `caaa.021.001.01` | Transaction Advice Response | 1,276 | 0 | 1 | 122 |
| ✅ | `caaa.021.001.02` | Transaction Advice Response | 1,314 | 0 | 1 | 119 |
| ✅ | `caaa.021.001.03` | Transaction Advice Response | 1,303 | 0 | 1 | 119 |
| ✅ | `caaa.021.001.04` | Transaction Advice Response | 1,270 | 0 | 1 | 120 |
| ✅ | `caaa.021.001.05` | Transaction Advice Response | 1,457 | 0 | 1 | 142 |
| ✅ | `caaa.021.001.06` | Transaction Advice Response | 1,458 | 0 | 2 | 142 |
| ✅ | `caaa.021.001.07` **latest** | Transaction Advice Response | 1,461 | 0 | 2 | 142 |
| ✅ | `caaa.022.001.01` | Acceptor Non Financial Request | 1,894 | 0 | 1 | 157 |
| ✅ | `caaa.022.001.02` | Acceptor Non Financial Request | 1,902 | 0 | 1 | 159 |
| ✅ | `caaa.022.001.03` | Acceptor Non Financial Request | 2,096 | 0 | 1 | 195 |
| ✅ | `caaa.022.001.04` | Acceptor Non Financial Request | 2,410 | 0 | 1 | 233 |
| ✅ | `caaa.022.001.05` | Acceptor Non Financial Request | 3,473 | 4 | 8 | 362 |
| ✅ | `caaa.022.001.06` **latest** | Acceptor Non Financial Request | 3,594 | 4 | 8 | 379 |
| ✅ | `caaa.023.001.01` | Acceptor Non Financial Response | 1,445 | 0 | 1 | 138 |
| ✅ | `caaa.023.001.02` | Acceptor Non Financial Response | 1,432 | 0 | 1 | 138 |
| ✅ | `caaa.023.001.03` | Acceptor Non Financial Response | 1,682 | 0 | 1 | 177 |
| ✅ | `caaa.023.001.04` | Acceptor Non Financial Response | 1,858 | 0 | 1 | 198 |
| ✅ | `caaa.023.001.05` | Acceptor Non Financial Response | 1,859 | 0 | 2 | 198 |
| ✅ | `caaa.023.001.06` **latest** | Acceptor Non Financial Response | 1,862 | 0 | 2 | 198 |
| ✅ | `caaa.024.001.01` | Acceptor Transaction Log Report Request | 1,414 | 0 | 1 | 119 |
| ✅ | `caaa.024.001.02` | Acceptor Transaction Log Report Request | 1,404 | 0 | 1 | 119 |
| ✅ | `caaa.024.001.03` | Acceptor Transaction Log Report Request | 1,371 | 0 | 1 | 120 |
| ✅ | `caaa.024.001.04` | Acceptor Transaction Log Report Request | 1,558 | 0 | 1 | 142 |
| ✅ | `caaa.024.001.05` | Acceptor Transaction Log Report Request | 2,621 | 4 | 8 | 271 |
| ✅ | `caaa.024.001.06` **latest** | Acceptor Transaction Log Report Request | 2,624 | 4 | 8 | 271 |
| ✅ | `caaa.025.001.01` | Acceptor Transaction Log Report Response | 2,649 | 0 | 1 | 247 |
| ✅ | `caaa.025.001.02` | Acceptor Transaction Log Report Response | 2,658 | 0 | 1 | 251 |
| ✅ | `caaa.025.001.03` | Acceptor Transaction Log Report Response | 6,903 | 0 | 2 | 690 |
| ✅ | `caaa.025.001.04` | Acceptor Transaction Log Report Response | 7,798 | 0 | 2 | 796 |
| ✅ | `caaa.025.001.05` | Acceptor Transaction Log Report Response | 10,008 | 8 | 16 | 1,072 |
| ✅ | `caaa.025.001.06` **latest** | Acceptor Transaction Log Report Response | 10,486 | 8 | 16 | 1,140 |
| ✅ | `caaa.026.001.01` | Acceptor To Acquirer Batch File Exchange | 15,932 | 0 | 1 | 1,535 |
| ✅ | `caaa.026.001.02` | Acceptor To Acquirer Batch File Exchange | 22,313 | 24 | 46 | 2,309 |
| ✅ | `caaa.026.001.03` **latest** | Acceptor To Acquirer Batch File Exchange | 23,048 | 24 | 46 | 2,411 |
| ✅ | `caaa.027.001.01` | Acquirer To Acceptor Batch File Exchange | 8,100 | 0 | 1 | 811 |
| ✅ | `caaa.027.001.02` | Acquirer To Acceptor Batch File Exchange | 8,106 | 0 | 7 | 811 |
| ✅ | `caaa.027.001.03` **latest** | Acquirer To Acceptor Batch File Exchange | 8,124 | 0 | 7 | 811 |

[All areas](../MessageCoverage.md)
